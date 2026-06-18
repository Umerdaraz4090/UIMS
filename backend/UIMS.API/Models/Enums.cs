namespace UIMS.API.Models;

public enum UserRole
{
    SuperAdmin,
    InventoryManager,
    DepartmentHead,
    Faculty,
    Student
}

public enum AssetStatus
{
    Available,
    Assigned,
    UnderMaintenance,
    Lost,
    Damaged,
    Retired
}

public enum AssignmentStatus
{
    Active,
    Returned,
    Overdue
}

public enum BorrowStatus
{
    Requested,
    Approved,
    Issued,
    Returned,
    Overdue
}

public enum PurchaseRequestStatus
{
    Pending,
    ManagerApproved,
    AdminApproved,
    Rejected,
    Completed
}

public enum PurchaseOrderStatus
{
    Ordered,
    Delivered,
    Cancelled
}

public enum MaintenanceStatus
{
    Pending,
    InProgress,
    Completed
}

public enum NotificationType
{
    AssetAssigned,
    AssetReturned,
    WarrantyExpiring,
    LowStock,
    PurchaseApproved,
    General
}
