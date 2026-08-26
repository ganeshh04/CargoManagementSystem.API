using CargoManagementSystem.API.Common.Models;
using CargoManagementSystem.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CargoManagementSystem.API.Common.Services
{
    public class IdempotencyService
    {
        private readonly AppDbContext _context;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        public IdempotencyService(AppDbContext context)
        {
            _context = context;
        }

        public string ComputeHash(object requestBody)
        {
            var json = JsonSerializer.Serialize(requestBody, _jsonOptions);
            var bytes = Encoding.UTF8.GetBytes(json);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        public async Task<IdempotencyRecord?> GetExistingRecord(string key)
        {
            return await _context.IdempotencyRecords
                .FirstOrDefaultAsync(x =>
                    x.Key == key &&
                    x.ExpiresAt > DateTime.UtcNow);
        }

        public async Task SaveRecord(string key, string requestHash, object response, int statusCode)
        {
            var record = new IdempotencyRecord
            {
                Key = key,
                RequestHash = requestHash,
                Response = JsonSerializer.Serialize(response, _jsonOptions),   // ← fixed
                StatusCode = statusCode,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            _context.IdempotencyRecords.Add(record);
            await _context.SaveChangesAsync();
        }

        public async Task CleanupExpiredAsync()
        {
            var expired = await _context.IdempotencyRecords
                .Where(r => r.ExpiresAt < DateTime.UtcNow)
                .ToListAsync();

            if (expired.Count > 0)
            {
                _context.IdempotencyRecords.RemoveRange(expired);
                await _context.SaveChangesAsync();
            }
        }

    }
}