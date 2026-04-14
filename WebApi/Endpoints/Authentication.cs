using Microsoft.AspNetCore.Routing;
using Application.Common.Interfaces;
using Infrastructure.Persistence.Repositries.Interfaces;
using Domain.Models;
using Application.Common.DTOs;

namespace WebApi.Endpoints
{
    public static class Authentication 
    {
        public static IEndpointRouteBuilder AddAuthEndpoints(
               this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/auth");

            group.MapPost("/register", async (
                LoginRequest req,
                IUserRepository users) =>
            {
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Email = req.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
                    Role = "User"
                };

                await users.Add(user);

                return Results.Ok();
            });

            group.MapPost("/login", async (
                HttpContext ctx,
                LoginRequest req,
                IAuthService auth) =>
            {
                var ip = ctx.Connection.RemoteIpAddress?.ToString();
                var ua = ctx.Request.Headers["User-Agent"].ToString();

                return Results.Ok(await auth.Login(req.Email, req.Password, ip, ua));
            });

            group.MapPost("/refresh", async (
                RefreshRequest req,
                IAuthService auth) =>
            {
                return Results.Ok(await auth.Refresh(req.RefreshToken));
            });

            return app;
        }
    }
}
