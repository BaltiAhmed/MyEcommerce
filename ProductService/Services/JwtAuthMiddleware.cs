using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace ProductService.Services
{
    public class JwtAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
                var email = jwt.Claims.FirstOrDefault(c => c.Type == "email" || c.Type == "unique_name")?.Value;

                if ((context.Request.Method == "POST" ||
                     context.Request.Method == "PUT" ||
                     context.Request.Method == "DELETE")
                    && email != "admin@admin.com")
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync("Forbidden: Que admin@admin.com peux modifier.");
                    return;
                }
            }

            await _next(context);
        }
    }
}
