using Application.Common.DTOs;
using Application.Common.Interfaces;
using Domain.Models;
using Infrastructure.Persistence.Repositries;
using Infrastructure.Persistence.Repositries.Interfaces;
using Persistence.JWT;
using Persistence.Repositries;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly SessionRepository _sessions;
        private readonly JwtService _jwt;

        public AuthService(
            IUserRepository users,
            SessionRepository sessions,
            JwtService jwt)
        {
            _users = users;
            _sessions = sessions;
            _jwt = jwt;
        }

        public async Task<AuthResponse> Login(
            string email,
            string password,
            string? ip,
            string? userAgent)
        {
            var user = await _users.GetByEmail(email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new UnauthorizedAccessException();

            var refresh = _jwt.GenerateRefreshToken();

            await _sessions.Add(new UserSession
            {
                UserId = user.Id,
                RefreshTokenHash = Hash(refresh),
                IpAddress = ip,
                UserAgent = userAgent,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            return new AuthResponse(
                _jwt.GenerateAccessToken(user),
                refresh);
        }

        public async Task<AuthResponse> Refresh(string refreshToken)
        {
            var hash = Hash(refreshToken);

            var session = await _sessions.GetByTokenHash(hash);

            if (session == null || session.IsRevoked || session.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedAccessException();

            session.IsRevoked = true;

            var user = await _users.GetById(session.UserId);

            var newRefresh = _jwt.GenerateRefreshToken();

            await _sessions.Add(new UserSession
            {
                UserId = user.Id,
                RefreshTokenHash = Hash(newRefresh),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            });

            return new AuthResponse(
                _jwt.GenerateAccessToken(user),
                newRefresh);
        }

        private string Hash(string token)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}
