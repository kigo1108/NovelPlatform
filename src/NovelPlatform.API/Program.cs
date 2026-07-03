using NovelPlatform.Application;
using NovelPlatform.Infrastructure;
using NovelPlatform.API.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

using NovelPlatform.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký các dịch vụ hệ thống
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Đăng ký OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddCustomSwagger();

// Cấu hình JWT Authentication
builder.Services.AddCustomAuthentication(builder.Configuration);

// 2. Đăng ký dịch vụ của các tầng (Application & Infrastructure)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// 3. Cấu hình SignalR và Redis Backplane để Scale-out nhiều instances
var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redisConnectionString))
{
    builder.Services.AddSignalR()
        .AddStackExchangeRedis(redisConnectionString, options =>
        {
            options.Configuration.ChannelPrefix = StackExchange.Redis.RedisChannel.Literal("NovelPlatform_SignalR");
        });
}
else
{
    builder.Services.AddSignalR();
}

var app = builder.Build();

// 4. Cấu hình HTTP Request Pipeline (Middleware)

// Đăng ký Global Exception Middleware xử lý lỗi tập trung
app.UseMiddleware<CustomExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // BẮT BUỘC nằm trước UseAuthorization
app.UseAuthorization();

// Map các API Controllers
app.MapControllers();

app.Run();
