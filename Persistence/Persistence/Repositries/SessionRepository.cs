using Domain.Models;
using Infrastructure.Persistence.Providers.SQLServer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositries
{
    public class SessionRepository
    {
        private readonly AppDbContext _db;

        public SessionRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task Add(UserSession session)
        {
            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();
        }

        public async Task<UserSession?> GetByTokenHash(string tokenHash)
        {
            return await _db.Sessions
                .FirstOrDefaultAsync(x => x.RefreshTokenHash == tokenHash);
        }

        public async Task<List<UserSession>> GetByUserId(Guid userId)
        {
            return await _db.Sessions
                .Where(x => x.UserId == userId && !x.IsRevoked)
                .ToListAsync();
        }

        public async Task Revoke(string tokenHash)
        {
            var session = await GetByTokenHash(tokenHash);

            if (session != null)
            {
                session.IsRevoked = true;
                await _db.SaveChangesAsync();
            }
        }

        public async Task RevokeAll(Guid userId)
        {
            var sessions = await _db.Sessions
                .Where(x => x.UserId == userId && !x.IsRevoked)
                .ToListAsync();

            foreach (var session in sessions)
            {
                session.IsRevoked = true;
            }

            await _db.SaveChangesAsync();
        }

        public async Task RemoveExpired()
        {
            var expired = await _db.Sessions
                .Where(x => x.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            _db.Sessions.RemoveRange(expired);
            await _db.SaveChangesAsync();
        }
    }
}
