using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace UIMS.API.Models;

public class LoginEntry
{
    [BsonElement("date")]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [BsonElement("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;
}

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("employeeId")]
    public string EmployeeId { get; set; } = string.Empty;

    [BsonElement("fullName")]
    public string FullName { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("passwordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("role")]
    [BsonRepresentation(BsonType.String)]
    public UserRole Role { get; set; }

    [BsonElement("departmentId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? DepartmentId { get; set; }

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("avatar")]
    public string Avatar { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("lastLogin")]
    public DateTime? LastLogin { get; set; }

    [BsonElement("loginHistory")]
    public List<LoginEntry> LoginHistory { get; set; } = new();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Department
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("code")]
    public string Code { get; set; } = string.Empty; // CS, SE, EE

    [BsonElement("headId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? HeadId { get; set; }

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("location")]
    public string Location { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Category
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("parentCategoryId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? ParentCategoryId { get; set; }

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("icon")]
    public string Icon { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
}

public class Asset
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("assetId")]
    public string AssetId { get; set; } = string.Empty; // e.g. CS-LAP-001

    [BsonElement("barcode")]
    public string Barcode { get; set; } = string.Empty;

    [BsonElement("qrCode")]
public string QrCodeBase64 { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("categoryId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? CategoryId { get; set; }

    [BsonElement("brand")]
    public string Brand { get; set; } = string.Empty;

    [BsonElement("model")]
    public string Model { get; set; } = string.Empty;

    [BsonElement("serialNumber")]
    public string SerialNumber { get; set; } = string.Empty;

    [BsonElement("purchaseDate")]
    public DateTime PurchaseDate { get; set; }

    [BsonElement("purchaseCost")]
    public decimal PurchaseCost { get; set; }

    [BsonElement("vendorId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? VendorId { get; set; }

    [BsonElement("warrantyExpiry")]
    public DateTime WarrantyExpiry { get; set; }

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public AssetStatus Status { get; set; } = AssetStatus.Available;

    [BsonElement("location")]
    public string Location { get; set; } = string.Empty;

    [BsonElement("departmentId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? DepartmentId { get; set; }

    [BsonElement("assignedUserId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssignedUserId { get; set; }

    [BsonElement("images")]
    public List<string> Images { get; set; } = new();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class StockItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("categoryId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? CategoryId { get; set; }

    [BsonElement("departmentId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? DepartmentId { get; set; }

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("minimumLevel")]
    public int MinimumLevel { get; set; }

    [BsonElement("unit")]
    public string Unit { get; set; } = "pcs"; // pieces, reams, etc.

    [BsonElement("location")]
    public string Location { get; set; } = string.Empty;

    [BsonElement("lastRestocked")]
    public DateTime LastRestocked { get; set; } = DateTime.UtcNow;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Assignment
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("assetId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssetId { get; set; }

    [BsonElement("assignedToUserId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssignedToUserId { get; set; }

    [BsonElement("assignedByUserId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssignedByUserId { get; set; }

    [BsonElement("assignedDate")]
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    [BsonElement("expectedReturnDate")]
    public DateTime ExpectedReturnDate { get; set; }

    [BsonElement("actualReturnDate")]
    public DateTime? ActualReturnDate { get; set; }

    [BsonElement("conditionOnAssign")]
    public string ConditionOnAssign { get; set; } = string.Empty;

    [BsonElement("conditionOnReturn")]
    public string ConditionOnReturn { get; set; } = string.Empty;

    [BsonElement("remarks")]
    public string Remarks { get; set; } = string.Empty;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public AssignmentStatus Status { get; set; } = AssignmentStatus.Active;
}

public class BorrowRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("assetId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssetId { get; set; }

    [BsonElement("borrowerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? BorrowerId { get; set; }

    [BsonElement("approvedById")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? ApprovedById { get; set; }

    [BsonElement("requestDate")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [BsonElement("issueDate")]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;

    [BsonElement("dueDate")]
    public DateTime DueDate { get; set; }

    [BsonElement("returnDate")]
    public DateTime? ReturnDate { get; set; }

    [BsonElement("fine")]
    public decimal Fine { get; set; }

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public BorrowStatus Status { get; set; } = BorrowStatus.Requested;

    [BsonElement("remarks")]
    public string Remarks { get; set; } = string.Empty;
}

public class PurchaseItem
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("estimatedCost")]
    public decimal EstimatedCost { get; set; }
}

public class ApprovalEntry
{
    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? UserId { get; set; }

    [BsonElement("action")]
    public string Action { get; set; } = string.Empty;

    [BsonElement("date")]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [BsonElement("remarks")]
    public string Remarks { get; set; } = string.Empty;
}

public class PurchaseRequest
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("requestedById")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? RequestedById { get; set; }

    [BsonElement("departmentId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? DepartmentId { get; set; }

    [BsonElement("items")]
    public List<PurchaseItem> Items { get; set; } = new();

    [BsonElement("totalEstimatedCost")]
    public decimal TotalEstimatedCost { get; set; }

    [BsonElement("justification")]
    public string Justification { get; set; } = string.Empty;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public PurchaseRequestStatus Status { get; set; } = PurchaseRequestStatus.Pending;

    [BsonElement("approvalHistory")]
    public List<ApprovalEntry> ApprovalHistory { get; set; } = new();

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class OrderItem
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("unitCost")]
    public decimal UnitCost { get; set; }

    [BsonElement("totalCost")]
    public decimal TotalCost { get; set; }
}

public class PurchaseOrder
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("poNumber")]
    public string PoNumber { get; set; } = string.Empty;

    [BsonElement("purchaseRequestId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? PurchaseRequestId { get; set; }

    [BsonElement("vendorId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? VendorId { get; set; }

    [BsonElement("items")]
    public List<OrderItem> Items { get; set; } = new();

    [BsonElement("totalCost")]
    public decimal TotalCost { get; set; }

    [BsonElement("orderDate")]
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [BsonElement("expectedDelivery")]
    public DateTime ExpectedDelivery { get; set; }

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Ordered;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Vendor
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("company")]
    public string Company { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("phone")]
    public string Phone { get; set; } = string.Empty;

    [BsonElement("address")]
    public string Address { get; set; } = string.Empty;

    [BsonElement("productsSupplied")]
    public List<string> ProductsSupplied { get; set; } = new();

    [BsonElement("rating")]
    public int Rating { get; set; } = 5;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MaintenanceRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("assetId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? AssetId { get; set; }

    [BsonElement("problem")]
    public string Problem { get; set; } = string.Empty;

    [BsonElement("technician")]
    public string Technician { get; set; } = string.Empty;

    [BsonElement("cost")]
    public decimal Cost { get; set; }

    [BsonElement("startDate")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    [BsonElement("endDate")]
    public DateTime? EndDate { get; set; }

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public MaintenanceStatus Status { get; set; } = MaintenanceStatus.Pending;

    [BsonElement("remarks")]
    public string Remarks { get; set; } = string.Empty;
}

public class Notification
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? UserId { get; set; }

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("message")]
    public string Message { get; set; } = string.Empty;

    [BsonElement("type")]
    [BsonRepresentation(BsonType.String)]
    public NotificationType Type { get; set; } = NotificationType.General;

    [BsonElement("isRead")]
    public bool IsRead { get; set; } = false;

    [BsonElement("link")]
    public string Link { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? UserId { get; set; }

    [BsonElement("userName")]
    public string UserName { get; set; } = string.Empty;

    [BsonElement("action")]
    public string Action { get; set; } = string.Empty;

    [BsonElement("entity")]
    public string Entity { get; set; } = string.Empty;

    [BsonElement("entityId")]
    public string EntityId { get; set; } = string.Empty;

    [BsonElement("details")]
    public string Details { get; set; } = string.Empty;

    [BsonElement("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;

    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class EmailSettings
{
    [BsonElement("smtpHost")]
    public string SmtpHost { get; set; } = string.Empty;

    [BsonElement("smtpPort")]
    public int SmtpPort { get; set; }

    [BsonElement("username")]
    public string Username { get; set; } = string.Empty;

    [BsonElement("password")]
    public string Password { get; set; } = string.Empty;
}

public class Settings
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("universityName")]
    public string UniversityName { get; set; } = "University of Science & Technology";

    [BsonElement("logo")]
    public string Logo { get; set; } = string.Empty;

    [BsonElement("theme")]
    public string Theme { get; set; } = "dark";

    [BsonElement("emailSettings")]
    public EmailSettings EmailSettings { get; set; } = new();

    [BsonElement("defaultCurrency")]
    public string DefaultCurrency { get; set; } = "PKR";

    [BsonElement("lowStockThreshold")]
    public int LowStockThreshold { get; set; } = 20;
}
