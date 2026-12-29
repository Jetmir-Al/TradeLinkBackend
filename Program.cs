using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TradeLinkBackend.Application.Auth.Interfaces;
using TradeLinkBackend.Application.Auth.Services;
using TradeLinkBackend.Application.Billings.Interfaces;
using TradeLinkBackend.Application.Billings.Services;
using TradeLinkBackend.Application.Catalog.Interfaces;
using TradeLinkBackend.Application.Catalog.Services;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Application.Organization.Services;
using TradeLinkBackend.Application.Shipments.Interfaces;
using TradeLinkBackend.Application.Shipments.Services;
using TradeLinkBackend.Domain.Data;
using TradeLinkBackend.Domain.Data.Common;
using TradeLinkBackend.Infrastructure;
using TradeLinkBackend.Infrastructure.Infrastructures;
using TradeLinkBackend.Infrastructure.Interfaces;
using TradeLinkBackend.Middlewares;
using TradeLinkBackend.Repositories.Auth.Interfaces;
using TradeLinkBackend.Repositories.Auth.Repository;
using TradeLinkBackend.Repositories.Billing.Interfaces;
using TradeLinkBackend.Repositories.Billing.Repository;
using TradeLinkBackend.Repositories.Catalog.Interfaces;
using TradeLinkBackend.Repositories.Catalog.Repository;
using TradeLinkBackend.Repositories.Notifications.Intefaces;
using TradeLinkBackend.Repositories.Notifications.Repository;
using TradeLinkBackend.Repositories.Organization.Interfaces;
using TradeLinkBackend.Repositories.Organization.Repository;
using TradeLinkBackend.Repositories.Purchase.Interfaces;
using TradeLinkBackend.Repositories.Purchase.Repository;
using TradeLinkBackend.Repositories.RFQ.Interfaces;
using TradeLinkBackend.Repositories.RFQ.Repository;
using TradeLinkBackend.Repositories.Shipments.Interfaces;
using TradeLinkBackend.Repositories.Shipments.Repository;
using TradeLinkBackend.Repositories.Trading.Interfaces;
using TradeLinkBackend.Repositories.Trading.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IPasswordResetTokenRepository, PasswordResetTokenRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IOrderApprovalLogRepository, OrderApprovalLogRepository>();
builder.Services.AddScoped<ITradingPartnershipRepository, TradingPartnershipRepository>();
builder.Services.AddScoped<IRfqRepository, RfqRequestRepository>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();

builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();



builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ITenantContext, HttpTenantContext>();


var jwtSettings = builder.Configuration.GetSection("JwtSettings");

var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JwtSettings:SecretKey is missing.");

builder.Services.AddSingleton<JwtTokenGenerator>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!))
        };
    });

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? ["https://localhost:5173", "http://localhost:5231", "https://localhost:7070"];

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: "TradeLinkPolicy",
                      policy =>
                      {
                          policy.WithOrigins(allowedOrigins)
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                      });
});


builder.Services.AddAuthorization();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DbInitializer.SeedAsync(db);
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseExceptionHandler();
app.UseCors("TradeLinkPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
