using Hangfire;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using NovelPlatform.API.Extensions;
using NovelPlatform.API.Hubs;
using NovelPlatform.API.Middlewares;
using NovelPlatform.Application;
using NovelPlatform.Infrastructure;
using NovelPlatform.Infrastructure.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký các dịch vụ hệ thống
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Đăng ký OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddCustomSwagger();

// Cấu hình JWT Authentication
builder.Services.AddCustomAuthentication(builder.Configuration);

// Đăng ký Serilog
builder.AddCustomSerilog();

// Đăng ký Health Checks
builder.Services.AddCustomHealthChecks(builder.Configuration);

// Đăng ký CORS
builder.Services.AddCustomCors(builder.Configuration);

// 2. Đăng ký dịch vụ của các tầng (Application & Infrastructure)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApiServices();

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
app.UseCors("AllowFrontend");
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    // Khởi chạy giao diện UI của Hangfire
    app.UseHangfireDashboard("/hangfire");
}


// Phục vụ file tĩnh từ wwwroot (cho phép truy cập trực tiếp /uploads/...)
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

// Map các API Controllers
app.MapControllers();

// Đăng ký SignalR Hub
app.MapHub<NotificationHub>("/hubs/notifications");



// Hẹn giờ chạy Job (Cron Job: Chạy mỗi 15 phút)
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    recurringJobManager.AddOrUpdate<ViewSyncJob>("sync-novel-views-job", job => job.ExecuteAsync(), "*/15 * * * *");
}

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description
            })
        };
        await context.Response.WriteAsJsonAsync(result);
    }
});

app.Run();
