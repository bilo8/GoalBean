using GoalBean.DAL.Data;
using GoalBean.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GoalBean.API.Infrastructure;
using GoalBean.DAL.Repositories.Authentication;
using GoalBean.BLL.Interfaces.Authentication;
using GoalBean.BLL.Services.Authentication;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using GoalBean.DAL.Repositories.Users;
using GoalBean.BLL.Interfaces.Users;
using GoalBean.BLL.Services.Users;
using GoalBean.API.Infrastructure;
using GoalBean.DAL.Data;
using GoalBean.DAL.Repositories.Categories;
using GoalBean.BLL.Interfaces.Categories;
using GoalBean.BLL.Services.Categories;
using GoalBean.DAL.Repositories.Products;
using GoalBean.BLL.Interfaces.Products;
using GoalBean.BLL.Services.Products;
using GoalBean.DAL.Repositories.CafeTables;
using GoalBean.BLL.Interfaces.CafeTables;
using GoalBean.BLL.Services.CafeTables;
using GoalBean.DAL.Repositories.Orders;
using GoalBean.BLL.Interfaces.Orders;
using GoalBean.BLL.Services.Orders;
using GoalBean.DAL.Repositories.Orders;
using GoalBean.DAL.Repositories.Payments;
using GoalBean.BLL.Interfaces.Payments;
using GoalBean.BLL.Services.Payments;
using GoalBean.DAL.Repositories.Settings;
using GoalBean.BLL.Interfaces.CafeSettings;
using GoalBean.BLL.Services.CafeSettings;


var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// SQL Server
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "DefaultConnection was not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity
builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    options.User.RequireUniqueEmail = false;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(15);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Authorization
builder.Services.AddAuthorization();


builder.Services.AddScoped<
    IAuthenticationRepository,
    AuthenticationRepository>();

builder.Services.AddScoped<
    IAuthenticationService,
    AuthenticationService>();

builder.Services.AddScoped<
    ICategoryRepository, CategoryRepository>();

builder.Services.AddScoped<
    ICategoryService, CategoryService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<
    IProductRepository, ProductRepository>();

builder.Services.AddScoped<
    IProductService, ProductService>();

builder.Services.AddScoped<
    ICafeTableRepository, CafeTableRepository>();

builder.Services.AddScoped<
    ICafeTableService, CafeTableService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddScoped<
    IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<
    IPaymentService, PaymentService>();

builder.Services.AddScoped<
    ICafeSettingsRepository, CafeSettingsRepository>();

builder.Services.AddScoped<
    ICafeSettingsService, CafeSettingsService>();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

builder.Services.AddOpenApi();


var app = builder.Build();

if (args.Contains("--seed-menu"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException(
            "Menu seeding is disabled outside Development.");

    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await MenuSeeder.SeedAsync(context);

    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

if (args.Contains("--seed-identity"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException(
            "Development seeding is disabled outside Development.");

    using var scope = app.Services.CreateScope();

    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);

    return;
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();