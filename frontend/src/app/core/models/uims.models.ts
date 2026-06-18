export enum UserRole {
  SuperAdmin = 'SuperAdmin',
  InventoryManager = 'InventoryManager',
  DepartmentHead = 'DepartmentHead',
  Faculty = 'Faculty',
  Student = 'Student'
}

export enum AssetStatus {
  Available = 'Available',
  Assigned = 'Assigned',
  UnderMaintenance = 'UnderMaintenance',
  Lost = 'Lost',
  Damaged = 'Damaged',
  Retired = 'Retired'
}

export enum AssignmentStatus {
  Active = 'Active',
  Returned = 'Returned',
  Overdue = 'Overdue'
}

export enum BorrowStatus {
  Requested = 'Requested',
  Approved = 'Approved',
  Issued = 'Issued',
  Returned = 'Returned',
  Overdue = 'Overdue'
}

export enum PurchaseRequestStatus {
  Pending = 'Pending',
  ManagerApproved = 'ManagerApproved',
  AdminApproved = 'AdminApproved',
  Rejected = 'Rejected',
  Completed = 'Completed'
}

export enum PurchaseOrderStatus {
  Ordered = 'Ordered',
  Delivered = 'Delivered',
  Cancelled = 'Cancelled'
}

export enum MaintenanceStatus {
  Pending = 'Pending',
  InProgress = 'InProgress',
  Completed = 'Completed'
}

export enum NotificationType {
  AssetAssigned = 'AssetAssigned',
  AssetReturned = 'AssetReturned',
  WarrantyExpiring = 'WarrantyExpiring',
  LowStock = 'LowStock',
  PurchaseApproved = 'PurchaseApproved',
  General = 'General'
}

export interface UserResponse {
  id: string;
  employeeId: string;
  fullName: string;
  email: string;
  role: UserRole;
  departmentId?: string;
  departmentName?: string;
  phone: string;
  avatar: string;
  isActive: boolean;
  lastLogin?: string;
}

export interface DepartmentResponse {
  id: string;
  name: string;
  code: string;
  headId?: string;
  headName?: string;
  description: string;
  location: string;
  isActive: boolean;
}

export interface CategoryResponse {
  id: string;
  name: string;
  parentCategoryId?: string;
  parentCategoryName?: string;
  description: string;
  icon: string;
  isActive: boolean;
  subCategories: CategoryResponse[];
}

export interface AssetResponse {
  id: string;
  assetId: string;
  barcode: string;
  qrCodeBase64: string;
  name: string;
  description: string;
  categoryId: string;
  categoryName: string;
  brand: string;
  model: string;
  serialNumber: string;
  purchaseDate: string;
  purchaseCost: number;
  vendorId?: string;
  vendorName?: string;
  warrantyExpiry: string;
  status: AssetStatus;
  location: string;
  departmentId: string;
  departmentName: string;
  assignedUserId?: string;
  assignedUserName?: string;
  images: string[];
  createdAt: string;
}

export interface StockResponse {
  id: string;
  name: string;
  categoryId: string;
  categoryName: string;
  departmentId: string;
  departmentName: string;
  quantity: number;
  minimumLevel: number;
  unit: string;
  location: string;
  lastRestocked: string;
  isLowStock: boolean;
}

export interface AssignmentResponse {
  id: string;
  assetId: string;
  assetName: string;
  assetCode: string;
  assignedToUserId: string;
  assignedToUserName: string;
  assignedByUserId: string;
  assignedByUserName: string;
  assignedDate: string;
  expectedReturnDate: string;
  actualReturnDate?: string;
  conditionOnAssign: string;
  conditionOnReturn: string;
  remarks: string;
  status: AssignmentStatus;
}

export interface BorrowResponse {
  id: string;
  assetId: string;
  assetName: string;
  borrowerId: string;
  borrowerName: string;
  approvedById?: string;
  approvedByName?: string;
  requestDate: string;
  issueDate: string;
  dueDate: string;
  returnDate?: string;
  fine: number;
  status: BorrowStatus;
  remarks: string;
}

export interface VendorResponse {
  id: string;
  name: string;
  company: string;
  email: string;
  phone: string;
  address: string;
  productsSupplied: string[];
  rating: number;
  isActive: boolean;
  createdAt: string;
}

export interface MaintenanceResponse {
  id: string;
  assetId: string;
  assetName: string;
  assetCode: string;
  problem: string;
  technician: string;
  cost: number;
  startDate: string;
  endDate?: string;
  status: MaintenanceStatus;
  remarks: string;
}

export interface NotificationResponse {
  id: string;
  userId: string;
  title: string;
  message: string;
  type: NotificationType;
  isRead: boolean;
  link: string;
  createdAt: string;
}

export interface AuditLogResponse {
  id: string;
  userId?: string;
  userName: string;
  action: string;
  entity: string;
  entityId: string;
  details: string;
  ipAddress: string;
  timestamp: string;
}

export interface DashboardStats {
  totalAssets: number;
  availableItems: number;
  assignedItems: number;
  damagedItems: number;
  lowStockAlerts: number;
  recentlyAddedAssets: AssetResponse[];
  recentTransactions: AuditLogResponse[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
