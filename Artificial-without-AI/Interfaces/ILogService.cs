using Artificial_without_AI.Models;

namespace Artificial_without_AI.Interfaces
{
    public interface ILogService
    {
        // 写入一条操作日志
        Task AddLogAsync(string action, string detail, int? userId = null, string username = "");
        // 查询日志（支持按操作类型、时间范围筛选 + 分页）
        Task<List<Log>> GetLogsAsync(string? action = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 50);
        // 日志总数（配合分页）
        Task<int> GetLogsCountAsync(string? action = null, DateTime? from = null, DateTime? to = null);
    }
}
