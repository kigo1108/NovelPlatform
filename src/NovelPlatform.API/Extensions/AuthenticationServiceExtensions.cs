using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using NovelPlatform.Infrastructure.Authorization;
using System.Text;

namespace NovelPlatform.API.Extensions
{
    public static class AuthenticationServiceExtensions
    {
        public static IServiceCollection AddCustomAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecret = configuration["Jwt:Secret"];
            if (string.IsNullOrWhiteSpace(jwtSecret)) throw new InvalidOperationException("Không tìm thấy cấu hình jwt");
            var jwtIssuer = configuration["Jwt:Issuer"];
            var jwtAudience = configuration["Jwt:Audience"];

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                        ValidateIssuer = true, 
                        ValidateAudience = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtAudience,
                        ClockSkew = System.TimeSpan.Zero,
                        RoleClaimType = System.Security.Claims.ClaimTypes.Role
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/notifications"))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });
            services.AddAuthorization(options =>
            {
                // Role-based policy dự phòng (nếu muốn dùng theo Role)                                         
                options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
                options.AddPolicy("RequireRootRole", policy => policy.RequireRole("Root"));

                // Permission-based policies                                                                    
                options.AddPolicy("CanApproveNovel", policy =>
                    policy.Requirements.Add(new PermissionRequirement("novel.approve")));
                options.AddPolicy("CanApproveAuthor", policy =>
                    policy.Requirements.Add(new PermissionRequirement("author.approve")));
                options.AddPolicy("CanManageNovel", policy =>
                    policy.Requirements.Add(new PermissionRequirement("novel.manage")));
                options.AddPolicy("CanManageUser", policy =>
                    policy.Requirements.Add(new PermissionRequirement("user.manage")));                          
                });
            services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
            return services;
        }
    }
}
