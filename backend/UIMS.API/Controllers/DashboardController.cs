using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Helpers;

namespace UIMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMongoCollection<Asset> _assets;
    private readonly IMongoCollection<StockItem> _stock;
    private readonly IMongoCollection<AuditLog> _auditLogs;
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<Category> _categories;

    public DashboardController(IMongoDatabase database)
    {
        _assets = database.GetCollection<Asset>("Assets");
        _stock = database.GetCollection<StockItem>("StockItems");
        _auditLogs = database.GetCollection<AuditLog>("AuditLogs");
        _departments = database.GetCollection<Department>("Departments");
        _categories = database.GetCollection<Category>("Categories");
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        long totalAssets = await _assets.CountDocumentsAsync(_ => true);
        long available = await _assets.CountDocumentsAsync(a => a.Status == AssetStatus.Available);
        long assigned = await _assets.CountDocumentsAsync(a => a.Status == AssetStatus.Assigned);
        long damaged = await _assets.CountDocumentsAsync(a => a.Status == AssetStatus.Damaged);

        var lowStockItems = await _stock.Find(s => s.Quantity <= s.MinimumLevel).ToListAsync();
        long lowStockCount = lowStockItems.Count;

        // Recent Assets
        var recentAssetsDb = await _assets.Find(_ => true)
            .SortByDescending(a => a.CreatedAt)
            .Limit(5)
            .ToListAsync();

        var recentAssets = new List<AssetResponseDto>();
        foreach (var a in recentAssetsDb)
        {
            var cat = await _categories.Find(c => c.Id == a.CategoryId).FirstOrDefaultAsync();
            var dept = await _departments.Find(d => d.Id == a.DepartmentId).FirstOrDefaultAsync();
            recentAssets.Add(new AssetResponseDto
            {
                Id = a.Id!,
                AssetId = a.AssetId,
                Name = a.Name,
                CategoryName = cat?.Name ?? "N/A",
                DepartmentName = dept?.Name ?? "N/A",
                Status = a.Status,
                PurchaseCost = a.PurchaseCost,
                CreatedAt = a.CreatedAt
            });
        }

        // Recent Transactions (from Audit logs)
        var recentTransactions = await _auditLogs.Find(_ => true)
            .SortByDescending(a => a.Timestamp)
            .Limit(5)
            .ToListAsync();

        return Ok(new DashboardStatsDto
        {
            TotalAssets = totalAssets,
            AvailableItems = available,
            AssignedItems = assigned,
            DamagedItems = damaged,
            LowStockAlerts = lowStockCount,
            RecentlyAddedAssets = recentAssets,
            RecentTransactions = recentTransactions
        });
    }

    [HttpGet("department-chart")]
    public async Task<IActionResult> GetDepartmentChart()
    {
        var departments = await _departments.Find(_ => true).ToListAsync();
        var labels = new List<string>();
        var values = new List<double>();

        foreach (var d in departments)
        {
            var count = await _assets.CountDocumentsAsync(a => a.DepartmentId == d.Id);
            if (count > 0)
            {
                labels.Add(d.Code);
                values.Add(count);
            }
        }

        return Ok(new ChartDataDto { Labels = labels, Values = values });
    }

    [HttpGet("category-chart")]
    public async Task<IActionResult> GetCategoryChart()
    {
        var categories = await _categories.Find(c => string.IsNullOrEmpty(c.ParentCategoryId)).ToListAsync();
        var labels = new List<string>();
        var values = new List<double>();

        foreach (var c in categories)
        {
            var count = await _assets.CountDocumentsAsync(a => a.CategoryId == c.Id);
            if (count > 0)
            {
                labels.Add(c.Name);
                values.Add(count);
            }
        }

        return Ok(new ChartDataDto { Labels = labels, Values = values });
    }
}
