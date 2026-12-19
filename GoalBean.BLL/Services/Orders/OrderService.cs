using GoalBean.BLL.DTOs.Orders;
using GoalBean.BLL.Interfaces.Orders;
using GoalBean.DAL.Enums;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.Orders;

namespace GoalBean.BLL.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CafeOrderDto>> GetOpenOrdersAsync()
        {
            var orders = await _repository.GetOpenOrdersAsync();

            return orders.Select(Map).ToList();
        }

        public async Task<CafeOrderDto?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);

            return order == null ? null : Map(order);
        }

        public async Task<OrderResult> OpenAsync(
            int userId, OpenOrderDto dto)
        {
            return await WriteAsync(async () =>
            {
                var table = await _repository
                    .GetTableAsync(dto.CafeTableId);

                if (table == null)
                    return new(Error: OrderError.TableNotFound);

                if (!table.IsActive)
                    return new(Error: OrderError.TableInactive);

                if (await _repository.HasOpenOrderAsync(
                    dto.CafeTableId))
                {
                    return new(Error: OrderError.TableOccupied);
                }

                var settings = await _repository.GetSettingsAsync();

                if (settings == null || settings.ExchangeRate <= 0)
                    return new(Error: OrderError.SettingsMissing);

                var order = new CafeOrder
                {
                    CafeTableId = table.CafeTableId,
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Status = OrderStatus.Open,
                    ExchangeRate = settings.ExchangeRate,
                    TotalUSD = 0m,
                    TotalLBP = 0
                };

                await _repository.AddOrderAsync(order);
                await _repository.SaveChangesAsync();

                var saved = await _repository
                    .GetByIdAsync(order.CafeOrderId);

                return new(Data: Map(saved!));
            });
        }

        public async Task<OrderResult> AddItemAsync(
            int orderId, AddOrderItemDto dto)
        {
            return await EditAsync(orderId, async order =>
            {
                if (dto.Quantity < 1 || dto.Quantity > 100)
                    return OrderError.InvalidQuantity;

                var product = await _repository
                    .GetProductAsync(dto.ProductId);

                if (product == null)
                    return OrderError.ProductNotFound;

                if (!product.IsAvailable)
                    return OrderError.ProductUnavailable;

                var existing = order.OrderItems.FirstOrDefault(
                    i => i.ProductId == dto.ProductId);

                if (existing != null)
                {
                    if (existing.Quantity + dto.Quantity > 100)
                        return OrderError.InvalidQuantity;

                    existing.Quantity += dto.Quantity;
                }
                else
                {
                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.ProductId,
                        ProductNameSnapshot = product.Name,
                        Quantity = dto.Quantity,
                        UnitPriceUSD = product.PriceUSD
                    });
                }

                return null;
            });
        }

        public async Task<OrderResult> UpdateItemAsync(
            int orderId,
            int itemId,
            UpdateOrderItemDto dto)
        {
            return await EditAsync(orderId, order =>
            {
                if (dto.Quantity < 1 || dto.Quantity > 100)
                    return Task.FromResult<OrderError?>(
                        OrderError.InvalidQuantity);

                var item = order.OrderItems.FirstOrDefault(
                    i => i.OrderItemId == itemId);

                if (item == null)
                    return Task.FromResult<OrderError?>(
                        OrderError.ItemNotFound);

                item.Quantity = dto.Quantity;

                return Task.FromResult<OrderError?>(null);
            });
        }

        public async Task<OrderResult> RemoveItemAsync(
            int orderId, int itemId)
        {
            return await EditAsync(orderId, order =>
            {
                var item = order.OrderItems.FirstOrDefault(
                    i => i.OrderItemId == itemId);

                if (item == null)
                    return Task.FromResult<OrderError?>(
                        OrderError.ItemNotFound);

                order.OrderItems.Remove(item);
                _repository.RemoveItem(item);

                return Task.FromResult<OrderError?>(null);
            });
        }

        private async Task<OrderResult> EditAsync(
            int orderId,
            Func<CafeOrder, Task<OrderError?>> edit)
        {
            return await WriteAsync(async () =>
            {
                var order = await _repository
                    .GetForUpdateAsync(orderId);

                if (order == null)
                    return new(Error: OrderError.NotFound);

                if (order.Status != OrderStatus.Open)
                    return new(Error: OrderError.OrderClosed);

                var error = await edit(order);

                if (error.HasValue)
                    return new(Error: error);

                if (!CalculateTotals(order))
                    return new(Error: OrderError.InvalidTotal);

                await _repository.SaveChangesAsync();

                var saved = await _repository.GetByIdAsync(orderId);

                return new(Data: Map(saved!));
            });
        }

        private static bool CalculateTotals(CafeOrder order)
        {
            try
            {
                decimal usd = order.OrderItems.Sum(
                    i => i.UnitPriceUSD * i.Quantity);

                if (usd < 0 || usd > 9999999999999999.99m)
                    return false;

                decimal lbp = decimal.Round(
                    usd * order.ExchangeRate,
                    0,
                    MidpointRounding.AwayFromZero);

                long totalLbp = checked((long)lbp);

                order.TotalUSD = usd;
                order.TotalLBP = totalLbp;

                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }

        private async Task<OrderResult> WriteAsync(
            Func<Task<OrderResult>> action)
        {
            try
            {
                return await _repository.InTransactionAsync(action);
            }
            catch (OrderWriteConflictException)
            {
                return new(Error: OrderError.WriteConflict);
            }
        }

        private static CafeOrderDto Map(CafeOrder order)
        {
            return new CafeOrderDto
            {
                CafeOrderId = order.CafeOrderId,
                CafeTableId = order.CafeTableId,
                TableNumber = order.CafeTable?.TableNumber,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                ExchangeRate = order.ExchangeRate,
                TotalUSD = order.TotalUSD,
                TotalLBP = order.TotalLBP,

                OrderItems = order.OrderItems.Select(i =>
                    new OrderItemDto
                    {
                        OrderItemId = i.OrderItemId,
                        ProductId = i.ProductId,
                        ProductName = i.ProductNameSnapshot,
                        Quantity = i.Quantity,
                        UnitPriceUSD = i.UnitPriceUSD
                    }).ToList()
            };
        }
    }
}