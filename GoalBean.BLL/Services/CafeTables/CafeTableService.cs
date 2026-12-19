using GoalBean.BLL.DTOs.CafeTables;
using GoalBean.BLL.Interfaces.CafeTables;
using GoalBean.DAL.Models;
using GoalBean.DAL.Repositories.CafeTables;

namespace GoalBean.BLL.Services.CafeTables
{
    public class CafeTableService : ICafeTableService
    {
        private readonly ICafeTableRepository _repository;

        public CafeTableService(ICafeTableRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CafeTableDto>> GetAllAsync(
            bool activeOnly)
        {
            var tables = await _repository.GetAllAsync(activeOnly);

            return tables.Select(Map).ToList();
        }

        public async Task<CafeTableDto?> GetByIdAsync(int id)
        {
            var table = await _repository.GetByIdAsync(id);

            return table == null ? null : Map(table);
        }

        public async Task<CafeTableResult> CreateAsync(
            CafeTableUpsertDto dto)
        {
            if (dto.TableNumber < 1 || dto.SeatCapacity < 1)
                return new(Error: CafeTableError.InvalidDetails);

            if (await _repository.NumberExistsAsync(dto.TableNumber))
                return new(Error: CafeTableError.DuplicateNumber);

            var table = new CafeTable
            {
                TableNumber = dto.TableNumber,
                SeatCapacity = dto.SeatCapacity,
                IsActive = dto.IsActive
            };

            await _repository.AddAsync(table);

            if (!await _repository.SaveChangesAsync())
                return new(Error: CafeTableError.DuplicateNumber);

            return new(Data: Map(table));
        }

        public async Task<CafeTableResult> UpdateAsync(
            int id, CafeTableUpsertDto dto)
        {
            var table = await _repository.GetByIdAsync(id);

            if (table == null)
                return new(Error: CafeTableError.NotFound);

            if (dto.TableNumber < 1 || dto.SeatCapacity < 1)
                return new(Error: CafeTableError.InvalidDetails);

            if (await _repository.NumberExistsAsync(
                dto.TableNumber, id))
            {
                return new(Error: CafeTableError.DuplicateNumber);
            }

            bool changingNumber =
                table.TableNumber != dto.TableNumber;

            bool deactivating =
                table.IsActive && !dto.IsActive;

            if ((changingNumber || deactivating) &&
                await _repository.HasOpenOrderAsync(id))
            {
                return new(Error: CafeTableError.HasOpenOrder);
            }

            table.TableNumber = dto.TableNumber;
            table.SeatCapacity = dto.SeatCapacity;
            table.IsActive = dto.IsActive;

            if (!await _repository.SaveChangesAsync())
                return new(Error: CafeTableError.DuplicateNumber);

            return new(Data: Map(table));
        }

        private static CafeTableDto Map(CafeTable table)
        {
            return new CafeTableDto
            {
                CafeTableId = table.CafeTableId,
                TableNumber = table.TableNumber,
                SeatCapacity = table.SeatCapacity,
                IsActive = table.IsActive
            };
        }
    }
}