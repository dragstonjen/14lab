using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("Lab14DB"));
builder.Services.AddScoped<GameService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Servers.Any()) {
        db.Servers.Add(new Server { Name = "DUIKT_Sanya_Server" });
        db.SaveChanges();
    }
}

app.MapControllers();
app.Run();

public class Server { public int Id { get; set; } public string Name { get; set; } = ""; }
public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Server> Servers { get; set; }
}
public class GameService {
    private readonly AppDbContext _db; private readonly IMemoryCache _cache; private readonly ILogger<GameService> _log;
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