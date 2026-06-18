using MongoDB.Driver;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Helpers;

namespace UIMS.API.Services;

// ── Department Service ──
public class DepartmentService
{
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Asset> _assets;

    public DepartmentService(IMongoDatabase database)
    {
        _departments = database.GetCollection<Department>("Departments");
        _users = database.GetCollection<User>("Users");
        _assets = database.GetCollection<Asset>("Assets");
    }

    public async Task<List<DepartmentResponseDto>> GetAllAsync()
    {
        var list = await _departments.Find(_ => true).ToListAsync();
        var dtos = new List<DepartmentResponseDto>();
        foreach (var d in list)
        {
            string? headName = null;
            if (!string.IsNullOrEmpty(d.HeadId))
            {
                var u = await _users.Find(usr => usr.Id == d.HeadId).FirstOrDefaultAsync();
                headName = u?.FullName;
            }
            dtos.Add(new DepartmentResponseDto
            {
                Id = d.Id!,
                Name = d.Name,
                Code = d.Code,
                HeadId = d.HeadId,
                HeadName = headName,
                Description = d.Description,
                Location = d.Location,
                IsActive = d.IsActive
            });
        }
        return dtos;
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(string id)
    {
        var d = await _departments.Find(dep => dep.Id == id).FirstOrDefaultAsync();
        if (d == null) return null;
        string? headName = null;
        if (!string.IsNullOrEmpty(d.HeadId))
        {
            var u = await _users.Find(usr => usr.Id == d.HeadId).FirstOrDefaultAsync();
            headName = u?.FullName;
        }
        return new DepartmentResponseDto
        {
            Id = d.Id!,
            Name = d.Name,
            Code = d.Code,
            HeadId = d.HeadId,
            HeadName = headName,
            Description = d.Description,
            Location = d.Location,
            IsActive = d.IsActive
        };
    }

    public async Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto)
    {
        var d = new Department
        {
            Name = dto.Name,
            Code = dto.Code.ToUpper(),
            HeadId = dto.HeadId,
            Description = dto.Description,
            Location = dto.Location,
            IsActive = true
        };
        await _departments.InsertOneAsync(d);
        return (await GetByIdAsync(d.Id!))!;
    }

    public async Task<bool> UpdateAsync(string id, UpdateDepartmentDto dto)
    {
        var res = await _departments.UpdateOneAsync(d => d.Id == id,
            Builders<Department>.Update
                .Set(d => d.Name, dto.Name)
                .Set(d => d.Code, dto.Code.ToUpper())
                .Set(d => d.HeadId, dto.HeadId)
                .Set(d => d.Description, dto.Description)
                .Set(d => d.Location, dto.Location)
                .Set(d => d.IsActive, dto.IsActive)
        );
        return res.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await _departments.DeleteOneAsync(d => d.Id == id);
        return res.DeletedCount > 0;
    }
}

// ── Category Service ──
public class CategoryService
{
    private readonly IMongoCollection<Category> _categories;

    public CategoryService(IMongoDatabase database)
    {
        _categories = database.GetCollection<Category>("Categories");
    }

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var all = await _categories.Find(_ => true).ToListAsync();
        var rootDtos = all.Where(c => string.IsNullOrEmpty(c.ParentCategoryId))
            .Select(c => MapToDto(c, all)).ToList();
        return rootDtos;
    }

    private CategoryResponseDto MapToDto(Category c, List<Category> all)
    {
        var parentName = string.IsNullOrEmpty(c.ParentCategoryId) ? null : all.FirstOrDefault(p => p.Id == c.ParentCategoryId)?.Name;
        var dto = new CategoryResponseDto
        {
            Id = c.Id!,
            Name = c.Name,
            ParentCategoryId = c.ParentCategoryId,
            ParentCategoryName = parentName,
            Description = c.Description,
            Icon = c.Icon,
            IsActive = c.IsActive
        };
        dto.SubCategories = all.Where(sub => sub.ParentCategoryId == c.Id)
            .Select(sub => MapToDto(sub, all)).ToList();
        return dto;
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(string id)
    {
        var c = await _categories.Find(cat => cat.Id == id).FirstOrDefaultAsync();
        if (c == null) return null;
        var all = await _categories.Find(_ => true).ToListAsync();
        return MapToDto(c, all);
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var cat = new Category
        {
            Name = dto.Name,
            ParentCategoryId = dto.ParentCategoryId,
            Description = dto.Description,
            Icon = dto.Icon,
            IsActive = true
        };
        await _categories.InsertOneAsync(cat);
        return (await GetByIdAsync(cat.Id!))!;
    }

    public async Task<bool> UpdateAsync(string id, UpdateCategoryDto dto)
    {
        var res = await _categories.UpdateOneAsync(c => c.Id == id,
            Builders<Category>.Update
                .Set(c => c.Name, dto.Name)
                .Set(c => c.ParentCategoryId, dto.ParentCategoryId)
                .Set(c => c.Description, dto.Description)
                .Set(c => c.Icon, dto.Icon)
                .Set(c => c.IsActive, dto.IsActive)
        );
        return res.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await _categories.DeleteOneAsync(c => c.Id == id);
        return res.DeletedCount > 0;
    }
}

// ── Asset Service ──
public class AssetService
{
    private readonly IMongoCollection<Asset> _assets;
    private readonly IMongoCollection<Category> _categories;
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Vendor> _vendors;
    private readonly QrCodeService _qrCodeService;

    public AssetService(IMongoDatabase database, QrCodeService qrCodeService)
    {
        _assets = database.GetCollection<Asset>("Assets");
        _categories = database.GetCollection<Category>("Categories");
        _departments = database.GetCollection<Department>("Departments");
        _users = database.GetCollection<User>("Users");
        _vendors = database.GetCollection<Vendor>("Vendors");
        _qrCodeService = qrCodeService;
    }

    public async Task<PagedResult<AssetResponseDto>> GetAllAsync(AssetFilterDto filter, PaginationParams @params)
    {
        var filterBuilder = Builders<Asset>.Filter;
        var query = filterBuilder.Empty;

        if (!string.IsNullOrEmpty(filter.Search))
        {
            query &= filterBuilder.Or(
                filterBuilder.Regex(a => a.Name, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                filterBuilder.Regex(a => a.AssetId, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                filterBuilder.Regex(a => a.Brand, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i")),
                filterBuilder.Regex(a => a.Model, new MongoDB.Bson.BsonRegularExpression(filter.Search, "i"))
            );
        }

        if (!string.IsNullOrEmpty(filter.CategoryId))
            query &= filterBuilder.Eq(a => a.CategoryId, filter.CategoryId);

        if (!string.IsNullOrEmpty(filter.DepartmentId))
            query &= filterBuilder.Eq(a => a.DepartmentId, filter.DepartmentId);

        if (filter.Status.HasValue)
            query &= filterBuilder.Eq(a => a.Status, filter.Status.Value);

        var total = await _assets.CountDocumentsAsync(query);
        var items = await _assets.Find(query)
            .Skip((@params.PageNumber - 1) * @params.PageSize)
            .Limit(@params.PageSize)
            .ToListAsync();

        var dtos = new List<AssetResponseDto>();
        foreach (var a in items)
        {
            var cat = await _categories.Find(c => c.Id == a.CategoryId).FirstOrDefaultAsync();
            var dept = await _departments.Find(d => d.Id == a.DepartmentId).FirstOrDefaultAsync();
            var usr = string.IsNullOrEmpty(a.AssignedUserId) ? null : await _users.Find(u => u.Id == a.AssignedUserId).FirstOrDefaultAsync();
            var vend = string.IsNullOrEmpty(a.VendorId) ? null : await _vendors.Find(v => v.Id == a.VendorId).FirstOrDefaultAsync();

            dtos.Add(new AssetResponseDto
            {
                Id = a.Id!,
                AssetId = a.AssetId,
                Barcode = a.Barcode,
                QrCodeBase64 = a.QrCodeBase64,
                Name = a.Name,
                Description = a.Description,
                CategoryId = a.CategoryId ?? string.Empty,
                CategoryName = cat?.Name ?? "Unknown",
                Brand = a.Brand,
                Model = a.Model,
                SerialNumber = a.SerialNumber,
                PurchaseDate = a.PurchaseDate,
                PurchaseCost = a.PurchaseCost,
                VendorId = a.VendorId,
                VendorName = vend?.Name,
                WarrantyExpiry = a.WarrantyExpiry,
                Status = a.Status,
                Location = a.Location,
                DepartmentId = a.DepartmentId ?? string.Empty,
                DepartmentName = dept?.Name ?? "Unknown",
                AssignedUserId = a.AssignedUserId,
                AssignedUserName = usr?.FullName,
                Images = a.Images,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            });
        }

        return new PagedResult<AssetResponseDto>(dtos, total, @params.PageNumber, @params.PageSize);
    }

    public async Task<AssetResponseDto?> GetByIdAsync(string id)
    {
        var a = await _assets.Find(asset => asset.Id == id).FirstOrDefaultAsync();
        if (a == null) return null;

        var cat = await _categories.Find(c => c.Id == a.CategoryId).FirstOrDefaultAsync();
        var dept = await _departments.Find(d => d.Id == a.DepartmentId).FirstOrDefaultAsync();
        var usr = string.IsNullOrEmpty(a.AssignedUserId) ? null : await _users.Find(u => u.Id == a.AssignedUserId).FirstOrDefaultAsync();
        var vend = string.IsNullOrEmpty(a.VendorId) ? null : await _vendors.Find(v => v.Id == a.VendorId).FirstOrDefaultAsync();

        return new AssetResponseDto
        {
            Id = a.Id!,
            AssetId = a.AssetId,
            Barcode = a.Barcode,
            QrCodeBase64 = a.QrCodeBase64,
            Name = a.Name,
            Description = a.Description,
            CategoryId = a.CategoryId ?? string.Empty,
            CategoryName = cat?.Name ?? "Unknown",
            Brand = a.Brand,
            Model = a.Model,
            SerialNumber = a.SerialNumber,
            PurchaseDate = a.PurchaseDate,
            PurchaseCost = a.PurchaseCost,
            VendorId = a.VendorId,
            VendorName = vend?.Name,
            WarrantyExpiry = a.WarrantyExpiry,
            Status = a.Status,
            Location = a.Location,
            DepartmentId = a.DepartmentId ?? string.Empty,
            DepartmentName = dept?.Name ?? "Unknown",
            AssignedUserId = a.AssignedUserId,
            AssignedUserName = usr?.FullName,
            Images = a.Images,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.UpdatedAt
        };
    }

    public async Task<AssetResponseDto> CreateAsync(CreateAssetDto dto)
    {
        var dept = await _departments.Find(d => d.Id == dto.DepartmentId).FirstOrDefaultAsync();
        var cat = await _categories.Find(c => c.Id == dto.CategoryId).FirstOrDefaultAsync();

        string deptCode = dept?.Code ?? "GEN";
        string catCode = cat?.Name.Substring(0, Math.Min(3, cat.Name.Length)).ToUpper() ?? "AST";

        // Count assets in same category & department
        var count = await _assets.CountDocumentsAsync(a => a.DepartmentId == dto.DepartmentId && a.CategoryId == dto.CategoryId);
        string assetId = $"{deptCode}-{catCode}-{(count + 1):D3}";
        string barcode = new Random().Next(10000000, 99999999).ToString();

        var asset = new Asset
        {
            AssetId = assetId,
            Barcode = barcode,
            Name = dto.Name,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            Brand = dto.Brand,
            Model = dto.Model,
            SerialNumber = dto.SerialNumber,
            PurchaseDate = dto.PurchaseDate,
            PurchaseCost = dto.PurchaseCost,
            VendorId = dto.VendorId,
            WarrantyExpiry = dto.WarrantyExpiry,
            Status = AssetStatus.Available,
            Location = dto.Location,
            DepartmentId = dto.DepartmentId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // QR Code generation
        asset.QrCodeBase64 = _qrCodeService.GenerateQrCodeBase64($"AssetId: {assetId}\nName: {asset.Name}\nSerial: {asset.SerialNumber}");

        await _assets.InsertOneAsync(asset);
        return (await GetByIdAsync(asset.Id!))!;
    }

    public async Task<bool> UpdateAsync(string id, UpdateAssetDto dto)
    {
        var res = await _assets.UpdateOneAsync(a => a.Id == id,
            Builders<Asset>.Update
                .Set(a => a.Name, dto.Name)
                .Set(a => a.Description, dto.Description)
                .Set(a => a.CategoryId, dto.CategoryId)
                .Set(a => a.Brand, dto.Brand)
                .Set(a => a.Model, dto.Model)
                .Set(a => a.SerialNumber, dto.SerialNumber)
                .Set(a => a.PurchaseDate, dto.PurchaseDate)
                .Set(a => a.PurchaseCost, dto.PurchaseCost)
                .Set(a => a.VendorId, dto.VendorId)
                .Set(a => a.WarrantyExpiry, dto.WarrantyExpiry)
                .Set(a => a.Status, dto.Status)
                .Set(a => a.Location, dto.Location)
                .Set(a => a.DepartmentId, dto.DepartmentId)
                .Set(a => a.AssignedUserId, dto.AssignedUserId)
                .Set(a => a.Images, dto.Images)
                .Set(a => a.UpdatedAt, DateTime.UtcNow)
        );
        return res.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await _assets.DeleteOneAsync(a => a.Id == id);
        return res.DeletedCount > 0;
    }
}
