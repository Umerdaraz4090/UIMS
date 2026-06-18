using MongoDB.Driver;
using ClosedXML.Excel;
using System.Text;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Helpers;

namespace UIMS.API.Services;

public class ReportService
{
    private readonly IMongoCollection<Asset> _assets;
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<Category> _categories;
    private readonly IMongoCollection<MaintenanceRecord> _maintenance;
    private readonly IMongoCollection<User> _users;

    public ReportService(IMongoDatabase database)
    {
        _assets = database.GetCollection<Asset>("Assets");
        _departments = database.GetCollection<Department>("Departments");
        _categories = database.GetCollection<Category>("Categories");
        _maintenance = database.GetCollection<MaintenanceRecord>("MaintenanceRecords");
        _users = database.GetCollection<User>("Users");
    }

    public async Task<byte[]> ExportToExcelAsync(string reportType, ReportFilterDto filter)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Report");

        if (reportType.ToLower() == "inventory")
        {
            worksheet.Cell(1, 1).Value = "Asset ID";
            worksheet.Cell(1, 2).Value = "Name";
            worksheet.Cell(1, 3).Value = "Category";
            worksheet.Cell(1, 4).Value = "Department";
            worksheet.Cell(1, 5).Value = "Status";
            worksheet.Cell(1, 6).Value = "Cost";

            var assets = await _assets.Find(_ => true).ToListAsync();
            for (int i = 0; i < assets.Count; i++)
            {
                var a = assets[i];
                var cat = await _categories.Find(c => c.Id == a.CategoryId).FirstOrDefaultAsync();
                var dept = await _departments.Find(d => d.Id == a.DepartmentId).FirstOrDefaultAsync();

                worksheet.Cell(i + 2, 1).Value = a.AssetId;
                worksheet.Cell(i + 2, 2).Value = a.Name;
                worksheet.Cell(i + 2, 3).Value = cat?.Name ?? "N/A";
                worksheet.Cell(i + 2, 4).Value = dept?.Name ?? "N/A";
                worksheet.Cell(i + 2, 5).Value = a.Status.ToString();
                worksheet.Cell(i + 2, 6).Value = (double)a.PurchaseCost;
            }
        }
        else
        {
            worksheet.Cell(1, 1).Value = "UIMS Report Detail";
            worksheet.Cell(2, 1).Value = "Exported on: " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        }

        worksheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportToCsvAsync(string reportType, ReportFilterDto filter)
    {
        var sb = new StringBuilder();
        if (reportType.ToLower() == "inventory")
        {
            sb.AppendLine("Asset ID,Name,Category,Department,Status,Cost");
            var assets = await _assets.Find(_ => true).ToListAsync();
            foreach (var a in assets)
            {
                var cat = await _categories.Find(c => c.Id == a.CategoryId).FirstOrDefaultAsync();
                var dept = await _departments.Find(d => d.Id == a.DepartmentId).FirstOrDefaultAsync();
                sb.AppendLine($"\"{a.AssetId}\",\"{a.Name}\",\"{cat?.Name ?? "N/A"}\",\"{dept?.Name ?? "N/A"}\",\"{a.Status}\",{a.PurchaseCost}");
            }
        }
        else
        {
            sb.AppendLine("UIMS CSV Report Output");
            sb.AppendLine($"ReportType: {reportType}");
            sb.AppendLine($"Date: {DateTime.UtcNow:yyyy-MM-dd}");
        }
        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}

public class DatabaseSeeder
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<Category> _categories;
    private readonly IMongoCollection<Settings> _settings;
    private readonly IMongoCollection<StockItem> _stock;
    private readonly IMongoCollection<Asset> _assets;

    public DatabaseSeeder(IMongoDatabase database)
    {
        _users = database.GetCollection<User>("Users");
        _departments = database.GetCollection<Department>("Departments");
        _categories = database.GetCollection<Category>("Categories");
        _settings = database.GetCollection<Settings>("Settings");
        _stock = database.GetCollection<StockItem>("StockItems");
        _assets = database.GetCollection<Asset>("Assets");
    }

    public async Task SeedAsync()
    {
        var count = await _users.CountDocumentsAsync(_ => true);
        if (count > 0) return; // DB already seeded

        // 1. Seed Departments
        var depts = new List<Department>
        {
            new() { Name = "Computer Science", Code = "CS", Description = "Department of CS", Location = "Block A" },
            new() { Name = "Software Engineering", Code = "SE", Description = "Department of SE", Location = "Block A" },
            new() { Name = "Electrical Engineering", Code = "EE", Description = "Department of EE", Location = "Block B" },
            new() { Name = "Civil Engineering", Code = "CE", Description = "Department of CE", Location = "Block C" },
            new() { Name = "Administration", Code = "ADMIN", Description = "Central Administration", Location = "Main Building" },
            new() { Name = "Accounts", Code = "ACCT", Description = "Accounts Department", Location = "Main Building" },
            new() { Name = "Library", Code = "LIB", Description = "University Central Library", Location = "Library Block" },
            new() { Name = "HR", Code = "HR", Description = "Human Resources", Location = "Main Building" },
            new() { Name = "Examination Cell", Code = "EXAM", Description = "Exam Control Office", Location = "Admin Annex" }
        };
        await _departments.InsertManyAsync(depts);

        // 2. Seed Main Categories
        var categories = new List<Category>
        {
            new() { Name = "IT Equipment", Description = "Laptops, Desktops, Servers", Icon = "computer", IsActive = true },
            new() { Name = "Furniture", Description = "Chairs, Tables, Desks", Icon = "chair", IsActive = true },
            new() { Name = "Lab Equipment", Description = "Oscilloscopes, Microcontrollers", Icon = "science", IsActive = true },
            new() { Name = "Stationery", Description = "Papers, Markers, Folders", Icon = "edit", IsActive = true },
            new() { Name = "Vehicles", Description = "University Buses, Vans, Cars", Icon = "directions_bus", IsActive = true }
        };
        await _categories.InsertManyAsync(categories);

        // Add subcategories
        var itCategory = await _categories.Find(c => c.Name == "IT Equipment").FirstAsync();
        var subCats = new List<Category>
        {
            new() { Name = "Laptops", ParentCategoryId = itCategory.Id, Description = "Notebook PCs", Icon = "laptop", IsActive = true },
            new() { Name = "PCs", ParentCategoryId = itCategory.Id, Description = "Desktop PCs", Icon = "desktop_windows", IsActive = true },
            new() { Name = "Printers", ParentCategoryId = itCategory.Id, Description = "Laser and Inkjet", Icon = "print", IsActive = true }
        };
        await _categories.InsertManyAsync(subCats);

        // 3. Seed SuperAdmin
        var adminDept = await _departments.Find(d => d.Code == "ADMIN").FirstAsync();
        var adminUser = new User
        {
            EmployeeId = "EMP-ADMIN-001",
            FullName = "Super Admin",
            Email = "admin@uims.edu",
            PasswordHash = PasswordHelper.HashPassword("Admin@123"),
            Role = UserRole.SuperAdmin,
            DepartmentId = adminDept.Id,
            Phone = "+923001234567",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _users.InsertOneAsync(adminUser);

        // Assign Admin as Head of Admin Dept
        await _departments.UpdateOneAsync(d => d.Id == adminDept.Id, Builders<Department>.Update.Set(d => d.HeadId, adminUser.Id));

        // 4. Seed Default Settings
        var settings = new Settings
        {
            UniversityName = "University of Engineering & Tech",
            Theme = "dark",
            DefaultCurrency = "PKR",
            LowStockThreshold = 20
        };
        await _settings.InsertOneAsync(settings);

        // 5. Seed sample stock (consumables)
        var csDept = await _departments.Find(d => d.Code == "CS").FirstAsync();
        var stationeryCat = await _categories.Find(c => c.Name == "Stationery").FirstAsync();
        var stockItems = new List<StockItem>
        {
            new()
            {
                Name = "Whiteboard Markers (Blue)",
                CategoryId = stationeryCat.Id,
                DepartmentId = csDept.Id,
                Quantity = 45,
                MinimumLevel = 20,
                Unit = "pieces",
                Location = "CS Storage Room",
                LastRestocked = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Name = "A4 Paper Reams",
                CategoryId = stationeryCat.Id,
                DepartmentId = csDept.Id,
                Quantity = 8,
                MinimumLevel = 15,
                Unit = "reams",
                Location = "CS Storage Room",
                LastRestocked = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            }
        };
        await _stock.InsertManyAsync(stockItems);

        // 6. Seed sample assets
        var laptopCat = await _categories.Find(c => c.Name == "Laptops").FirstAsync();
        var sampleAssets = new List<Asset>
        {
            new()
            {
                AssetId = "CS-LAP-001",
                Barcode = "48291037",
                Name = "Dell Latitude 5420",
                Description = "Faculty laptop",
                CategoryId = laptopCat.Id,
                Brand = "Dell",
                Model = "Latitude 5420",
                SerialNumber = "DL5420-001",
                PurchaseDate = DateTime.UtcNow.AddMonths(-6),
                PurchaseCost = 125000,
                WarrantyExpiry = DateTime.UtcNow.AddYears(2),
                Status = AssetStatus.Available,
                Location = "CS Lab 2",
                DepartmentId = csDept.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        await _assets.InsertManyAsync(sampleAssets);
    }
}
