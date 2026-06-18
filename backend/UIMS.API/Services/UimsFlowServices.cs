using MongoDB.Driver;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Helpers;

namespace UIMS.API.Services;

// ── Stock Service ──
public class StockService
{
    private readonly IMongoCollection<StockItem> _stock;
    private readonly IMongoCollection<Category> _categories;
    private readonly IMongoCollection<Department> _departments;
    private readonly NotificationService _notificationService;

    public StockService(IMongoDatabase database, NotificationService notificationService)
    {
        _stock = database.GetCollection<StockItem>("StockItems");
        _categories = database.GetCollection<Category>("Categories");
        _departments = database.GetCollection<Department>("Departments");
        _notificationService = notificationService;
    }

    public async Task<PagedResult<StockResponseDto>> GetAllAsync(PaginationParams @params)
    {
        var total = await _stock.CountDocumentsAsync(_ => true);
        var items = await _stock.Find(_ => true)
            .Skip((@params.PageNumber - 1) * @params.PageSize)
            .Limit(@params.PageSize)
            .ToListAsync();

        var dtos = new List<StockResponseDto>();
        foreach (var s in items)
        {
            var cat = await _categories.Find(c => c.Id == s.CategoryId).FirstOrDefaultAsync();
            var dept = await _departments.Find(d => d.Id == s.DepartmentId).FirstOrDefaultAsync();

            dtos.Add(new StockResponseDto
            {
                Id = s.Id!,
                Name = s.Name,
                CategoryId = s.CategoryId ?? string.Empty,
                CategoryName = cat?.Name ?? "Unknown",
                DepartmentId = s.DepartmentId ?? string.Empty,
                DepartmentName = dept?.Name ?? "Unknown",
                Quantity = s.Quantity,
                MinimumLevel = s.MinimumLevel,
                Unit = s.Unit,
                Location = s.Location,
                LastRestocked = s.LastRestocked
            });
        }
        return new PagedResult<StockResponseDto>(dtos, total, @params.PageNumber, @params.PageSize);
    }

    public async Task<StockResponseDto?> GetByIdAsync(string id)
    {
        var s = await _stock.Find(stock => stock.Id == id).FirstOrDefaultAsync();
        if (s == null) return null;
        var cat = await _categories.Find(c => c.Id == s.CategoryId).FirstOrDefaultAsync();
        var dept = await _departments.Find(d => d.Id == s.DepartmentId).FirstOrDefaultAsync();

        return new StockResponseDto
        {
            Id = s.Id!,
            Name = s.Name,
            CategoryId = s.CategoryId ?? string.Empty,
            CategoryName = cat?.Name ?? "Unknown",
            DepartmentId = s.DepartmentId ?? string.Empty,
            DepartmentName = dept?.Name ?? "Unknown",
            Quantity = s.Quantity,
            MinimumLevel = s.MinimumLevel,
            Unit = s.Unit,
            Location = s.Location,
            LastRestocked = s.LastRestocked
        };
    }

    public async Task<StockResponseDto> CreateAsync(CreateStockDto dto)
    {
        var item = new StockItem
        {
            Name = dto.Name,
            CategoryId = dto.CategoryId,
            DepartmentId = dto.DepartmentId,
            Quantity = dto.Quantity,
            MinimumLevel = dto.MinimumLevel,
            Unit = dto.Unit,
            Location = dto.Location,
            LastRestocked = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };
        await _stock.InsertOneAsync(item);

        if (item.Quantity <= item.MinimumLevel)
        {
            await _notificationService.CreateAsync(null, "Low Stock Alert", $"Stock item '{item.Name}' is low: {item.Quantity} {item.Unit} remaining.", NotificationType.LowStock);
        }

        return (await GetByIdAsync(item.Id!))!;
    }

    public async Task<bool> UpdateQuantityAsync(string id, int change)
    {
        var item = await _stock.Find(s => s.Id == id).FirstOrDefaultAsync();
        if (item == null) return false;

        item.Quantity += change;
        if (item.Quantity < 0) item.Quantity = 0;
        item.LastRestocked = change > 0 ? DateTime.UtcNow : item.LastRestocked;

        await _stock.ReplaceOneAsync(s => s.Id == id, item);

        if (item.Quantity <= item.MinimumLevel)
        {
            await _notificationService.CreateAsync(null, "Low Stock Alert", $"Stock item '{item.Name}' is low: {item.Quantity} {item.Unit} remaining.", NotificationType.LowStock);
        }

        return true;
    }
}

// ── Assignment Service ──
public class AssignmentService
{
    private readonly IMongoCollection<Assignment> _assignments;
    private readonly IMongoCollection<Asset> _assets;
    private readonly IMongoCollection<User> _users;
    private readonly NotificationService _notificationService;

    public AssignmentService(IMongoDatabase database, NotificationService notificationService)
    {
        _assignments = database.GetCollection<Assignment>("Assignments");
        _assets = database.GetCollection<Asset>("Assets");
        _users = database.GetCollection<User>("Users");
        _notificationService = notificationService;
    }

    public async Task<PagedResult<AssignmentResponseDto>> GetAllAsync(PaginationParams @params)
    {
        var total = await _assignments.CountDocumentsAsync(_ => true);
        var items = await _assignments.Find(_ => true)
            .Skip((@params.PageNumber - 1) * @params.PageSize)
            .Limit(@params.PageSize)
            .ToListAsync();

        var dtos = new List<AssignmentResponseDto>();
        foreach (var a in items)
        {
            var asset = await _assets.Find(asst => asst.Id == a.AssetId).FirstOrDefaultAsync();
            var targetUser = await _users.Find(u => u.Id == a.AssignedToUserId).FirstOrDefaultAsync();
            var assignerUser = await _users.Find(u => u.Id == a.AssignedByUserId).FirstOrDefaultAsync();

            dtos.Add(new AssignmentResponseDto
            {
                Id = a.Id!,
                AssetId = a.AssetId ?? string.Empty,
                AssetName = asset?.Name ?? "Unknown Asset",
                AssetCode = asset?.AssetId ?? string.Empty,
                AssignedToUserId = a.AssignedToUserId ?? string.Empty,
                AssignedToUserName = targetUser?.FullName ?? "Unknown User",
                AssignedByUserId = a.AssignedByUserId ?? string.Empty,
                AssignedByUserName = assignerUser?.FullName ?? "Unknown Assigner",
                AssignedDate = a.AssignedDate,
                ExpectedReturnDate = a.ExpectedReturnDate,
                ActualReturnDate = a.ActualReturnDate,
                ConditionOnAssign = a.ConditionOnAssign,
                ConditionOnReturn = a.ConditionOnReturn,
                Remarks = a.Remarks,
                Status = a.Status
            });
        }
        return new PagedResult<AssignmentResponseDto>(dtos, total, @params.PageNumber, @params.PageSize);
    }

    public async Task<AssignmentResponseDto> AssignAsync(CreateAssignmentDto dto, string assignerId)
    {
        var a = new Assignment
        {
            AssetId = dto.AssetId,
            AssignedToUserId = dto.AssignedToUserId,
            AssignedByUserId = assignerId,
            AssignedDate = DateTime.UtcNow,
            ExpectedReturnDate = dto.ExpectedReturnDate,
            ConditionOnAssign = dto.ConditionOnAssign,
            Remarks = dto.Remarks,
            Status = AssignmentStatus.Active
        };

        await _assignments.InsertOneAsync(a);
        await _assets.UpdateOneAsync(asst => asst.Id == dto.AssetId,
            Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.Assigned).Set(asst => asst.AssignedUserId, dto.AssignedToUserId));

        var asset = await _assets.Find(asst => asst.Id == dto.AssetId).FirstOrDefaultAsync();
        await _notificationService.CreateAsync(dto.AssignedToUserId, "Asset Assigned", $"Asset '{asset?.Name}' has been assigned to you.", NotificationType.AssetAssigned);

        // Fetch & return complete info
        var targetUser = await _users.Find(u => u.Id == a.AssignedToUserId).FirstOrDefaultAsync();
        var assignerUser = await _users.Find(u => u.Id == a.AssignedByUserId).FirstOrDefaultAsync();

        return new AssignmentResponseDto
        {
            Id = a.Id!,
            AssetId = a.AssetId!,
            AssetName = asset?.Name ?? "Unknown",
            AssetCode = asset?.AssetId ?? "",
            AssignedToUserId = a.AssignedToUserId!,
            AssignedToUserName = targetUser?.FullName ?? "",
            AssignedByUserId = a.AssignedByUserId!,
            AssignedByUserName = assignerUser?.FullName ?? "",
            AssignedDate = a.AssignedDate,
            ExpectedReturnDate = a.ExpectedReturnDate,
            ConditionOnAssign = a.ConditionOnAssign,
            Remarks = a.Remarks,
            Status = a.Status
        };
    }

    public async Task<bool> ReturnAsync(string id, ReturnAssignmentDto dto)
    {
        var a = await _assignments.Find(asg => asg.Id == id).FirstOrDefaultAsync();
        if (a == null) return false;

        a.ActualReturnDate = DateTime.UtcNow;
        a.ConditionOnReturn = dto.ConditionOnReturn;
        a.Remarks = dto.Remarks;
        a.Status = AssignmentStatus.Returned;

        await _assignments.ReplaceOneAsync(asg => asg.Id == id, a);
        await _assets.UpdateOneAsync(asst => asst.Id == a.AssetId,
            Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.Available).Set(asst => asst.AssignedUserId, null));

        var asset = await _assets.Find(asst => asst.Id == a.AssetId).FirstOrDefaultAsync();
        await _notificationService.CreateAsync(a.AssignedToUserId, "Asset Returned", $"Asset '{asset?.Name}' return processed successfully.", NotificationType.AssetReturned);

        return true;
    }
}

// ── Borrow Service ──
public class BorrowService
{
    private readonly IMongoCollection<BorrowRecord> _borrows;
    private readonly IMongoCollection<Asset> _assets;
    private readonly IMongoCollection<User> _users;
    private readonly NotificationService _notificationService;

    public BorrowService(IMongoDatabase database, NotificationService notificationService)
    {
        _borrows = database.GetCollection<BorrowRecord>("BorrowRecords");
        _assets = database.GetCollection<Asset>("Assets");
        _users = database.GetCollection<User>("Users");
        _notificationService = notificationService;
    }

    public async Task<List<BorrowResponseDto>> GetAllAsync()
    {
        var items = await _borrows.Find(_ => true).SortByDescending(b => b.RequestDate).ToListAsync();
        var dtos = new List<BorrowResponseDto>();
        foreach (var b in items)
        {
            var asset = await _assets.Find(asst => asst.Id == b.AssetId).FirstOrDefaultAsync();
            var borrower = await _users.Find(u => u.Id == b.BorrowerId).FirstOrDefaultAsync();
            var approved = string.IsNullOrEmpty(b.ApprovedById) ? null : await _users.Find(u => u.Id == b.ApprovedById).FirstOrDefaultAsync();

            dtos.Add(new BorrowResponseDto
            {
                Id = b.Id!,
                AssetId = b.AssetId ?? string.Empty,
                AssetName = asset?.Name ?? "Unknown Asset",
                BorrowerId = b.BorrowerId ?? string.Empty,
                BorrowerName = borrower?.FullName ?? "Unknown User",
                ApprovedById = b.ApprovedById,
                ApprovedByName = approved?.FullName,
                RequestDate = b.RequestDate,
                IssueDate = b.IssueDate,
                DueDate = b.DueDate,
                ReturnDate = b.ReturnDate,
                Fine = b.Fine,
                Status = b.Status,
                Remarks = b.Remarks
            });
        }
        return dtos;
    }

    public async Task<BorrowResponseDto> RequestAsync(CreateBorrowRequestDto dto, string borrowerId)
    {
        var b = new BorrowRecord
        {
            AssetId = dto.AssetId,
            BorrowerId = borrowerId,
            RequestDate = DateTime.UtcNow,
            DueDate = dto.DueDate,
            Status = BorrowStatus.Requested,
            Remarks = dto.Remarks
        };
        await _borrows.InsertOneAsync(b);

        var asset = await _assets.Find(asst => asst.Id == dto.AssetId).FirstOrDefaultAsync();
        await _notificationService.CreateAsync(null, "Borrow Request Submitted", $"User requested to borrow '{asset?.Name}'. Approval required.", NotificationType.General);

        var borrower = await _users.Find(u => u.Id == borrowerId).FirstOrDefaultAsync();
        return new BorrowResponseDto
        {
            Id = b.Id!,
            AssetId = b.AssetId!,
            AssetName = asset?.Name ?? "",
            BorrowerId = b.BorrowerId!,
            BorrowerName = borrower?.FullName ?? "",
            RequestDate = b.RequestDate,
            DueDate = b.DueDate,
            Status = b.Status,
            Remarks = b.Remarks
        };
    }

    public async Task<bool> ApproveAsync(string id, string approvedById)
    {
        var res = await _borrows.UpdateOneAsync(b => b.Id == id,
            Builders<BorrowRecord>.Update.Set(b => b.Status, BorrowStatus.Approved).Set(b => b.ApprovedById, approvedById));

        var record = await _borrows.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (record != null)
        {
            await _notificationService.CreateAsync(record.BorrowerId, "Borrow Request Approved", "Your borrow request has been approved. You can collect the asset.", NotificationType.General);
        }
        return res.ModifiedCount > 0;
    }

    public async Task<bool> IssueAsync(string id)
    {
        var record = await _borrows.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (record == null) return false;

        record.Status = BorrowStatus.Issued;
        record.IssueDate = DateTime.UtcNow;
        await _borrows.ReplaceOneAsync(b => b.Id == id, record);

        await _assets.UpdateOneAsync(asst => asst.Id == record.AssetId,
            Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.Assigned).Set(asst => asst.AssignedUserId, record.BorrowerId));

        return true;
    }

    public async Task<bool> ReturnAsync(string id, ReturnBorrowDto dto)
    {
        var record = await _borrows.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (record == null) return false;

        record.Status = BorrowStatus.Returned;
        record.ReturnDate = DateTime.UtcNow;
        record.Fine = dto.Fine;
        record.Remarks = dto.Remarks;

        await _borrows.ReplaceOneAsync(b => b.Id == id, record);
        await _assets.UpdateOneAsync(asst => asst.Id == record.AssetId,
            Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.Available).Set(asst => asst.AssignedUserId, null));

        return true;
    }
}

// ── Purchase Service ──
public class PurchaseService
{
    private readonly IMongoCollection<PurchaseRequest> _requests;
    private readonly IMongoCollection<PurchaseOrder> _orders;
    private readonly IMongoCollection<Department> _departments;
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Vendor> _vendors;

    public PurchaseService(IMongoDatabase database)
    {
        _requests = database.GetCollection<PurchaseRequest>("PurchaseRequests");
        _orders = database.GetCollection<PurchaseOrder>("PurchaseOrders");
        _departments = database.GetCollection<Department>("Departments");
        _users = database.GetCollection<User>("Users");
        _vendors = database.GetCollection<Vendor>("Vendors");
    }

    public async Task<List<PurchaseRequestResponseDto>> GetRequestsAsync()
    {
        var items = await _requests.Find(_ => true).ToListAsync();
        var dtos = new List<PurchaseRequestResponseDto>();
        foreach (var r in items)
        {
            var req = await _users.Find(u => u.Id == r.RequestedById).FirstOrDefaultAsync();
            var dept = await _departments.Find(d => d.Id == r.DepartmentId).FirstOrDefaultAsync();

            dtos.Add(new PurchaseRequestResponseDto
            {
                Id = r.Id!,
                RequestedById = r.RequestedById ?? string.Empty,
                RequestedByName = req?.FullName ?? "Unknown",
                DepartmentId = r.DepartmentId ?? string.Empty,
                DepartmentName = dept?.Name ?? "Unknown",
                Items = r.Items,
                TotalEstimatedCost = r.TotalEstimatedCost,
                Justification = r.Justification,
                Status = r.Status,
                ApprovalHistory = r.ApprovalHistory,
                CreatedAt = r.CreatedAt
            });
        }
        return dtos;
    }

    public async Task<PurchaseRequestResponseDto> CreateRequestAsync(CreatePurchaseRequestDto dto, string requesterId)
    {
        var reqUser = await _users.Find(u => u.Id == requesterId).FirstOrDefaultAsync();
        var r = new PurchaseRequest
        {
            RequestedById = requesterId,
            DepartmentId = reqUser?.DepartmentId,
            Items = dto.Items,
            TotalEstimatedCost = dto.Items.Sum(i => i.Quantity * i.EstimatedCost),
            Justification = dto.Justification,
            Status = PurchaseRequestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        await _requests.InsertOneAsync(r);
        return (await GetRequestsAsync()).First(req => req.Id == r.Id);
    }

    public async Task<bool> ApproveRequestAsync(string id, string userId, ApprovePurchaseDto dto)
    {
        var r = await _requests.Find(req => req.Id == id).FirstOrDefaultAsync();
        if (r == null) return false;

        var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
        var actionText = dto.Approve ? "Approved" : "Rejected";

        r.Status = dto.Approve 
            ? (user?.Role == UserRole.SuperAdmin ? PurchaseRequestStatus.AdminApproved : PurchaseRequestStatus.ManagerApproved) 
            : PurchaseRequestStatus.Rejected;

        r.ApprovalHistory.Add(new ApprovalEntry
        {
            UserId = userId,
            Action = actionText,
            Date = DateTime.UtcNow,
            Remarks = dto.Remarks
        });

        await _requests.ReplaceOneAsync(req => req.Id == id, r);
        return true;
    }

    public async Task<List<PurchaseOrderResponseDto>> GetOrdersAsync()
    {
        var items = await _orders.Find(_ => true).ToListAsync();
        var dtos = new List<PurchaseOrderResponseDto>();
        foreach (var o in items)
        {
            var vend = await _vendors.Find(v => v.Id == o.VendorId).FirstOrDefaultAsync();
            dtos.Add(new PurchaseOrderResponseDto
            {
                Id = o.Id!,
                PoNumber = o.PoNumber,
                PurchaseRequestId = o.PurchaseRequestId ?? string.Empty,
                VendorId = o.VendorId ?? string.Empty,
                VendorName = vend?.Name ?? "Unknown",
                Items = o.Items,
                TotalCost = o.TotalCost,
                OrderDate = o.OrderDate,
                ExpectedDelivery = o.ExpectedDelivery,
                Status = o.Status,
                CreatedAt = o.CreatedAt
            });
        }
        return dtos;
    }

    public async Task<PurchaseOrderResponseDto> CreateOrderAsync(CreatePurchaseOrderDto dto)
    {
        string poNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(100, 999)}";
        var o = new PurchaseOrder
        {
            PoNumber = poNumber,
            PurchaseRequestId = dto.PurchaseRequestId,
            VendorId = dto.VendorId,
            Items = dto.Items,
            TotalCost = dto.Items.Sum(i => i.Quantity * i.UnitCost),
            OrderDate = DateTime.UtcNow,
            ExpectedDelivery = dto.ExpectedDelivery,
            Status = PurchaseOrderStatus.Ordered,
            CreatedAt = DateTime.UtcNow
        };
        await _orders.InsertOneAsync(o);

        await _requests.UpdateOneAsync(req => req.Id == dto.PurchaseRequestId,
            Builders<PurchaseRequest>.Update.Set(req => req.Status, PurchaseRequestStatus.Completed));

        return (await GetOrdersAsync()).First(ord => ord.Id == o.Id);
    }

    public async Task<bool> UpdateOrderStatusAsync(string id, PurchaseOrderStatus status)
    {
        var res = await _orders.UpdateOneAsync(o => o.Id == id, Builders<PurchaseOrder>.Update.Set(o => o.Status, status));
        return res.ModifiedCount > 0;
    }
}

// ── Vendor Service ──
public class VendorService
{
    private readonly IMongoCollection<Vendor> _vendors;

    public VendorService(IMongoDatabase database)
    {
        _vendors = database.GetCollection<Vendor>("Vendors");
    }

    public async Task<List<VendorResponseDto>> GetAllAsync()
    {
        var list = await _vendors.Find(_ => true).ToListAsync();
        return list.Select(v => new VendorResponseDto
        {
            Id = v.Id!,
            Name = v.Name,
            Company = v.Company,
            Email = v.Email,
            Phone = v.Phone,
            Address = v.Address,
            ProductsSupplied = v.ProductsSupplied,
            Rating = v.Rating,
            IsActive = v.IsActive,
            CreatedAt = v.CreatedAt
        }).ToList();
    }

    public async Task<VendorResponseDto?> GetByIdAsync(string id)
    {
        var v = await _vendors.Find(vend => vend.Id == id).FirstOrDefaultAsync();
        if (v == null) return null;
        return new VendorResponseDto
        {
            Id = v.Id!,
            Name = v.Name,
            Company = v.Company,
            Email = v.Email,
            Phone = v.Phone,
            Address = v.Address,
            ProductsSupplied = v.ProductsSupplied,
            Rating = v.Rating,
            IsActive = v.IsActive,
            CreatedAt = v.CreatedAt
        };
    }

    public async Task<VendorResponseDto> CreateAsync(CreateVendorDto dto)
    {
        var v = new Vendor
        {
            Name = dto.Name,
            Company = dto.Company,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            ProductsSupplied = dto.ProductsSupplied,
            Rating = dto.Rating,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        await _vendors.InsertOneAsync(v);
        return (await GetByIdAsync(v.Id!))!;
    }

    public async Task<bool> UpdateAsync(string id, UpdateVendorDto dto)
    {
        var res = await _vendors.UpdateOneAsync(v => v.Id == id,
            Builders<Vendor>.Update
                .Set(v => v.Name, dto.Name)
                .Set(v => v.Company, dto.Company)
                .Set(v => v.Email, dto.Email)
                .Set(v => v.Phone, dto.Phone)
                .Set(v => v.Address, dto.Address)
                .Set(v => v.ProductsSupplied, dto.ProductsSupplied)
                .Set(v => v.Rating, dto.Rating)
                .Set(v => v.IsActive, dto.IsActive)
        );
        return res.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await _vendors.DeleteOneAsync(v => v.Id == id);
        return res.DeletedCount > 0;
    }
}

// ── Maintenance Service ──
public class MaintenanceService
{
    private readonly IMongoCollection<MaintenanceRecord> _records;
    private readonly IMongoCollection<Asset> _assets;

    public MaintenanceService(IMongoDatabase database)
    {
        _records = database.GetCollection<MaintenanceRecord>("MaintenanceRecords");
        _assets = database.GetCollection<Asset>("Assets");
    }

    public async Task<List<MaintenanceResponseDto>> GetAllAsync()
    {
        var items = await _records.Find(_ => true).ToListAsync();
        var dtos = new List<MaintenanceResponseDto>();
        foreach (var r in items)
        {
            var asset = await _assets.Find(asst => asst.Id == r.AssetId).FirstOrDefaultAsync();
            dtos.Add(new MaintenanceResponseDto
            {
                Id = r.Id!,
                AssetId = r.AssetId ?? string.Empty,
                AssetName = asset?.Name ?? "Unknown Asset",
                AssetCode = asset?.AssetId ?? string.Empty,
                Problem = r.Problem,
                Technician = r.Technician,
                Cost = r.Cost,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Status = r.Status,
                Remarks = r.Remarks
            });
        }
        return dtos;
    }

    public async Task<MaintenanceResponseDto> CreateAsync(CreateMaintenanceDto dto)
    {
        var r = new MaintenanceRecord
        {
            AssetId = dto.AssetId,
            Problem = dto.Problem,
            Technician = dto.Technician,
            Cost = dto.Cost,
            StartDate = DateTime.UtcNow,
            Status = MaintenanceStatus.Pending,
            Remarks = dto.Remarks
        };
        await _records.InsertOneAsync(r);
        await _assets.UpdateOneAsync(asst => asst.Id == dto.AssetId, Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.UnderMaintenance));

        var asset = await _assets.Find(asst => asst.Id == r.AssetId).FirstOrDefaultAsync();
        return new MaintenanceResponseDto
        {
            Id = r.Id!,
            AssetId = r.AssetId!,
            AssetName = asset?.Name ?? "",
            AssetCode = asset?.AssetId ?? "",
            Problem = r.Problem,
            Technician = r.Technician,
            Cost = r.Cost,
            StartDate = r.StartDate,
            Status = r.Status,
            Remarks = r.Remarks
        };
    }

    public async Task<bool> UpdateAsync(string id, UpdateMaintenanceDto dto)
    {
        var r = await _records.Find(rec => rec.Id == id).FirstOrDefaultAsync();
        if (r == null) return false;

        r.Technician = dto.Technician;
        r.Cost = dto.Cost;
        r.Status = dto.Status;
        r.Remarks = dto.Remarks;
        r.EndDate = dto.EndDate ?? (dto.Status == MaintenanceStatus.Completed ? DateTime.UtcNow : null);

        await _records.ReplaceOneAsync(rec => rec.Id == id, r);

        if (r.Status == MaintenanceStatus.Completed)
        {
            await _assets.UpdateOneAsync(asst => asst.Id == r.AssetId, Builders<Asset>.Update.Set(asst => asst.Status, AssetStatus.Available));
        }

        return true;
    }
}
