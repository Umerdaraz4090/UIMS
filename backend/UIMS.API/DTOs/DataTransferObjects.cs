using System.ComponentModel.DataAnnotations;
using UIMS.API.Models;

namespace UIMS.API.DTOs;

// ── Auth DTOs ──
public class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; }

    public string? DepartmentId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public UserResponseDto User { get; set; } = null!;
}

public class ChangePasswordRequest
{
    [Required]
    public string OldPassword { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}

// ── User DTOs ──
public class CreateUserDto : RegisterRequest { }

public class UpdateUserDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    public UserRole Role { get; set; }
    public string? DepartmentId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class UserResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastLogin { get; set; }
}

// ── Department DTOs ──
public class CreateDepartmentDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Code { get; set; } = string.Empty;

    public string? HeadId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

public class UpdateDepartmentDto : CreateDepartmentDto
{
    public bool IsActive { get; set; } = true;
}

public class DepartmentResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? HeadId { get; set; }
    public string? HeadName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

// ── Category DTOs ──
public class CreateCategoryDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string? ParentCategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}

public class UpdateCategoryDto : CreateCategoryDto
{
    public bool IsActive { get; set; } = true;
}

public class CategoryResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<CategoryResponseDto> SubCategories { get; set; } = new();
}

// ── Asset DTOs ──
public class CreateAssetDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Required]
    public string CategoryId { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;

    [Required]
    public DateTime PurchaseDate { get; set; }

    [Required]
    public decimal PurchaseCost { get; set; }

    public string? VendorId { get; set; }

    [Required]
    public DateTime WarrantyExpiry { get; set; }

    [Required]
    public string Location { get; set; } = string.Empty;

    [Required]
    public string DepartmentId { get; set; } = string.Empty;
}

public class UpdateAssetDto : CreateAssetDto
{
    public AssetStatus Status { get; set; }
    public string? AssignedUserId { get; set; }
    public List<string> Images { get; set; } = new();
}

public class AssetResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string AssetId { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string QrCodeBase64 { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal PurchaseCost { get; set; }
    public string? VendorId { get; set; }
    public string? VendorName { get; set; }
    public DateTime WarrantyExpiry { get; set; }
    public AssetStatus Status { get; set; }
    public string Location { get; set; } = string.Empty;
    public string DepartmentId { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? AssignedUserId { get; set; }
    public string? AssignedUserName { get; set; }
    public List<string> Images { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AssetFilterDto
{
    public string? Search { get; set; }
    public string? CategoryId { get; set; }
    public string? DepartmentId { get; set; }
    public AssetStatus? Status { get; set; }
}

// ── Stock DTOs ──
public class CreateStockDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string CategoryId { get; set; } = string.Empty;

    [Required]
    public string DepartmentId { get; set; } = string.Empty;

    [Required]
    public int Quantity { get; set; }

    [Required]
    public int MinimumLevel { get; set; }

    public string Unit { get; set; } = "pcs";
    public string Location { get; set; } = string.Empty;
}

public class UpdateStockDto : CreateStockDto { }

public class StockResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string DepartmentId { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int MinimumLevel { get; set; }
    public string Unit { get; set; } = "pcs";
    public string Location { get; set; } = string.Empty;
    public DateTime LastRestocked { get; set; }
    public bool IsLowStock => Quantity <= MinimumLevel;
}

public class AddStockQuantityDto
{
    [Required]
    public int Quantity { get; set; }
}

// ── Assignment DTOs ──
public class CreateAssignmentDto
{
    [Required]
    public string AssetId { get; set; } = string.Empty;

    [Required]
    public string AssignedToUserId { get; set; } = string.Empty;

    [Required]
    public DateTime ExpectedReturnDate { get; set; }

    public string ConditionOnAssign { get; set; } = "Good";
    public string Remarks { get; set; } = string.Empty;
}

public class ReturnAssignmentDto
{
    public string ConditionOnReturn { get; set; } = "Good";
    public string Remarks { get; set; } = string.Empty;
}

public class AssignmentResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string AssetId { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string AssetCode { get; set; } = string.Empty;
    public string AssignedToUserId { get; set; } = string.Empty;
    public string AssignedToUserName { get; set; } = string.Empty;
    public string AssignedByUserId { get; set; } = string.Empty;
    public string AssignedByUserName { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public string ConditionOnAssign { get; set; } = string.Empty;
    public string ConditionOnReturn { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
    public AssignmentStatus Status { get; set; }
}

// ── Borrow DTOs ──
public class CreateBorrowRequestDto
{
    [Required]
    public string AssetId { get; set; } = string.Empty;

    [Required]
    public DateTime DueDate { get; set; }

    public string Remarks { get; set; } = string.Empty;
}

public class ReturnBorrowDto
{
    public decimal Fine { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

public class BorrowResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string AssetId { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string BorrowerId { get; set; } = string.Empty;
    public string BorrowerName { get; set; } = string.Empty;
    public string? ApprovedById { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public decimal Fine { get; set; }
    public BorrowStatus Status { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

// ── Purchase DTOs ──
public class CreatePurchaseRequestDto
{
    [Required]
    public List<PurchaseItem> Items { get; set; } = new();

    [Required]
    public string Justification { get; set; } = string.Empty;
}

public class ApprovePurchaseDto
{
    [Required]
    public bool Approve { get; set; }

    public string Remarks { get; set; } = string.Empty;
}

public class CreatePurchaseOrderDto
{
    [Required]
    public string PurchaseRequestId { get; set; } = string.Empty;

    [Required]
    public string VendorId { get; set; } = string.Empty;

    [Required]
    public DateTime ExpectedDelivery { get; set; }

    [Required]
    public List<OrderItem> Items { get; set; } = new();
}

public class PurchaseRequestResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string RequestedById { get; set; } = string.Empty;
    public string RequestedByName { get; set; } = string.Empty;
    public string DepartmentId { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public List<PurchaseItem> Items { get; set; } = new();
    public decimal TotalEstimatedCost { get; set; }
    public string Justification { get; set; } = string.Empty;
    public PurchaseRequestStatus Status { get; set; }
    public List<ApprovalEntry> ApprovalHistory { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class PurchaseOrderResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string PoNumber { get; set; } = string.Empty;
    public string PurchaseRequestId { get; set; } = string.Empty;
    public string VendorId { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalCost { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime ExpectedDelivery { get; set; }
    public PurchaseOrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Vendor DTOs ──
public class CreateVendorDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Company { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public List<string> ProductsSupplied { get; set; } = new();
    public int Rating { get; set; } = 5;
}

public class UpdateVendorDto : CreateVendorDto
{
    public bool IsActive { get; set; } = true;
}

public class VendorResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<string> ProductsSupplied { get; set; } = new();
    public int Rating { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Maintenance DTOs ──
public class CreateMaintenanceDto
{
    [Required]
    public string AssetId { get; set; } = string.Empty;

    [Required]
    public string Problem { get; set; } = string.Empty;

    public string Technician { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

public class UpdateMaintenanceDto
{
    public string Technician { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public MaintenanceStatus Status { get; set; }
    public string Remarks { get; set; } = string.Empty;
    public DateTime? EndDate { get; set; }
}

public class MaintenanceResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string AssetId { get; set; } = string.Empty;
    public string AssetName { get; set; } = string.Empty;
    public string AssetCode { get; set; } = string.Empty;
    public string Problem { get; set; } = string.Empty;
    public string Technician { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public MaintenanceStatus Status { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

// ── Dashboard DTOs ──
public class DashboardStatsDto
{
    public long TotalAssets { get; set; }
    public long AvailableItems { get; set; }
    public long AssignedItems { get; set; }
    public long DamagedItems { get; set; }
    public long LowStockAlerts { get; set; }
    public List<AssetResponseDto> RecentlyAddedAssets { get; set; } = new();
    public List<AuditLog> RecentTransactions { get; set; } = new();
}

public class ChartDataDto
{
    public List<string> Labels { get; set; } = new();
    public List<double> Values { get; set; } = new();
}

// ── Settings DTOs ──
public class UpdateSettingsDto
{
    [Required]
    public string UniversityName { get; set; } = string.Empty;

    public string Logo { get; set; } = string.Empty;
    public string Theme { get; set; } = "dark";
    public EmailSettings EmailSettings { get; set; } = new();
    public string DefaultCurrency { get; set; } = "PKR";
    public int LowStockThreshold { get; set; } = 20;
}

public class SettingsResponseDto : UpdateSettingsDto
{
    public string Id { get; set; } = string.Empty;
}

// ── Notification DTOs ──
public class NotificationResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public string Link { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ── Report DTOs ──
public class ReportFilterDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? DepartmentId { get; set; }
    public string? CategoryId { get; set; }
    public string ReportType { get; set; } = "inventory"; // inventory, financial, maintenance, user-assets
}
