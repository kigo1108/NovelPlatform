using Amazon.Auth.AccessControlPolicy;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using NovelPlatform.Infrastructure.Authorization;
using System.Text;

namespace NovelPlatform.API.Extensions
{
    public static class AuthenticationServiceExtensions
    {
        public static IServiceCollection AddCustomAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSecret = configuration["Jwt:Secret"] ?? "uwTBaVlJBkCqIKSqyGBQlqUOaWo23QK9QSloMboCILT";
            
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                        ValidateIssuer = false, // True nếu bạn có Issuer thật
                        ValidateAudience = false,
                        ClockSkew = System.TimeSpan.Zero,
                        RoleClaimType = System.Security.Claims.ClaimTypes.Role
                    };
                });
            services.AddAuthorization(options =>
            {
                // Role-based policy dự phòng (nếu muốn dùng theo Role)                                         
                options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));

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
