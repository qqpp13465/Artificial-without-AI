using Artificial_without_AI.Interfaces;
using Artificial_without_AI.Models;
using Microsoft.EntityFrameworkCore;

namespace Artificial_without_AI.Service
{
    public class LogService : ILogService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task AddLogAsync(string action, string detail, int? userId = null, string username = "")
        {
            var log = new Log
            {
                Action = action,
                Detail = detail,
                UserId = userId,
                Username = username,
                IpAddress = GetClientIp(),
                CreatedAt = DateTime.Now
            };
            _db.Logs.Add(log);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Log>> GetLogsAsync(string? action = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 50)
        {
            var query = _db.Logs.AsQueryable();

            if (!string.IsNullOrEmpty(action))
                query = query.Where(l => l.Action == action);
            if (from.HasValue)
                query = query.Where(l => l.CreatedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(l => l.CreatedAt <= to.Value);

            return await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetLogsCountAsync(string? action = null, DateTime? from = null, DateTime? to = null)
        {
            var query = _db.Logs.AsQueryable();

            if (!string.IsNullOrEmpty(action))
                query = query.Where(l => l.Action == action);
            if (from.HasValue)
                query = query.Where(l => l.CreatedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(l => l.CreatedAt <= to.Value);

            return await query.CountAsync();
        }

        private string GetClientIp()
        {
            var context = _httpContextAccessor.HttpContext;
            var forwarded = context?.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(forwarded))
                return forwarded.Split(',')[0].Trim();
            return context?.Connection.RemoteIpAddress?.ToString() ?? "未知";
        }
    }
}
