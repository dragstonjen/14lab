using Microsoft.Extensions.Caching.Memory;
using Lab14API.Data;
using Lab14API.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab14API.Services {
    public class GameService {
        private readonly AppDbContext _db;
        private readonly IMemoryCache _cache;
        private readonly ILogger<GameService> _log;

        public GameService(AppDbContext db, IMemoryCache cache, ILogger<GameService> log) {
            _db = db; _cache = cache; _log = log;
        }

        public async Task<List<Server>> GetServersAsync() {
            if (!_cache.TryGetValue("list", out List<Server>? data)) {
                _log.LogWarning("⚠️ CACHE MISS: Завантажую з бази...");
                data = await _db.Servers.ToListAsync();
                _cache.Set("list", data, TimeSpan.FromMinutes(5));
            } else {
                _log.LogInformation("✅ CACHE HIT: Дані з пам'яті!");
            }
            return data!;
        }
    }
}