using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Services;
using UIMS.API.Helpers;

namespace UIMS.API.Controllers;

// ── Assets Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly AssetService _assetService;
    private readonly AuditService _auditService;

    public AssetsController(AssetService assetService, AuditService auditService)
    {
        _assetService = assetService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] AssetFilterDto filter, [FromQuery] PaginationParams @params)
    {
        return Ok(await _assetService.GetAllAsync(filter, @params));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var a = await _assetService.GetByIdAsync(id);
        if (a == null) return NotFound();
        return Ok(a);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Create([FromBody] CreateAssetDto dto)
    {
        var a = await _assetService.CreateAsync(dto);
        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Create Asset", "Asset", a.Id, $"Created asset {a.AssetId} ({a.Name})", ip);
        return CreatedAtAction(nameof(GetById), new { id = a.Id }, a);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateAssetDto dto)
    {
        var success = await _assetService.UpdateAsync(id, dto);
        if (!success) return BadRequest();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Update Asset", "Asset", id, $"Updated asset {id}", ip);
        return Ok(new { message = "Asset updated successfully" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _assetService.DeleteAsync(id);
        if (!success) return NotFound();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Delete Asset", "Asset", id, $"Deleted asset {id}", ip);
        return Ok(new { message = "Asset deleted successfully" });
    }
}

// ── Stock Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockController : ControllerBase
{
    private readonly StockService _stockService;
    private readonly AuditService _auditService;

    public StockController(StockService stockService, AuditService auditService)
    {
        _stockService = stockService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams @params)
    {
        return Ok(await _stockService.GetAllAsync(@params));
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Create([FromBody] CreateStockDto dto)
    {
        var item = await _stockService.CreateAsync(dto);
        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Create Stock Item", "StockItem", item.Id, $"Created stock item '{item.Name}'", ip);
        return Ok(item);
    }

    [HttpPut("{id}/update-quantity")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> UpdateQuantity(string id, [FromBody] AddStockQuantityDto dto)
    {
        var success = await _stockService.UpdateQuantityAsync(id, dto.Quantity);
        if (!success) return NotFound();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Update Stock Quantity", "StockItem", id, $"Adjusted quantity by {dto.Quantity}", ip);
        return Ok(new { message = "Stock quantity updated successfully" });
    }
}

// ── Assignments Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly AssignmentService _assignmentService;
    private readonly AuditService _auditService;

    public AssignmentsController(AssignmentService assignmentService, AuditService auditService)
    {
        _assignmentService = assignmentService;
        _auditService = auditService;
    }

    [HttpGet]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams @params)
    {
        return Ok(await _assignmentService.GetAllAsync(@params));
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Assign([FromBody] CreateAssignmentDto dto)
    {
        var assignerId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(assignerId)) return Unauthorized();

        var res = await _assignmentService.AssignAsync(dto, assignerId);
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(assignerId, actorName, "Assign Asset", "Asset", dto.AssetId, $"Assigned asset to user {dto.AssignedToUserId}", ip);
        return Ok(res);
    }

    [HttpPut("{id}/return")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Return(string id, [FromBody] ReturnAssignmentDto dto)
    {
        var success = await _assignmentService.ReturnAsync(id, dto);
        if (!success) return BadRequest();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Return Asset", "Assignment", id, "Processed return of asset", ip);
        return Ok(new { message = "Asset returned successfully" });
    }
}

// ── Borrow Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BorrowController : ControllerBase
{
    private readonly BorrowService _borrowService;
    private readonly AuditService _auditService;

    public BorrowController(BorrowService borrowService, AuditService auditService)
    {
        _borrowService = borrowService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _borrowService.GetAllAsync());
    }

    [HttpPost("request")]
    public async Task<IActionResult> Request([FromBody] CreateBorrowRequestDto dto)
    {
        var borrowerId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(borrowerId)) return Unauthorized();

        var res = await _borrowService.RequestAsync(dto, borrowerId);
        return Ok(res);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Approve(string id)
    {
        var approvedById = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(approvedById)) return Unauthorized();

        var success = await _borrowService.ApproveAsync(id, approvedById);
        return success ? Ok(new { message = "Request approved" }) : BadRequest();
    }

    [HttpPut("{id}/issue")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Issue(string id)
    {
        var success = await _borrowService.IssueAsync(id);
        return success ? Ok(new { message = "Item issued" }) : BadRequest();
    }

    [HttpPut("{id}/return")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Return(string id, [FromBody] ReturnBorrowDto dto)
    {
        var success = await _borrowService.ReturnAsync(id, dto);
        return success ? Ok(new { message = "Item returned successfully" }) : BadRequest();
    }
}

// ── Purchase Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseController : ControllerBase
{
    private readonly PurchaseService _purchaseService;

    public PurchaseController(PurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        return Ok(await _purchaseService.GetRequestsAsync());
    }

    [HttpPost("requests")]
    public async Task<IActionResult> CreateRequest([FromBody] CreatePurchaseRequestDto dto)
    {
        var reqId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(reqId)) return Unauthorized();

        var res = await _purchaseService.CreateRequestAsync(dto, reqId);
        return Ok(res);
    }

    [HttpPut("requests/{id}/approve")]
    public async Task<IActionResult> ApproveRequest(string id, [FromBody] ApprovePurchaseDto dto)
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var success = await _purchaseService.ApproveRequestAsync(id, userId, dto);
        return success ? Ok(new { message = "Purchase request updated" }) : BadRequest();
    }

    [HttpGet("orders")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> GetOrders()
    {
        return Ok(await _purchaseService.GetOrdersAsync());
    }

    [HttpPost("orders")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> CreateOrder([FromBody] CreatePurchaseOrderDto dto)
    {
        var res = await _purchaseService.CreateOrderAsync(dto);
        return Ok(res);
    }

    [HttpPut("orders/{id}/status")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> UpdateOrderStatus(string id, [FromBody] string status)
    {
        if (Enum.TryParse<PurchaseOrderStatus>(status, true, out var orderStatus))
        {
            var success = await _purchaseService.UpdateOrderStatusAsync(id, orderStatus);
            return success ? Ok(new { message = "Order status updated" }) : BadRequest();
        }
        return BadRequest(new { message = "Invalid status string" });
    }
}

// ── Vendors Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,InventoryManager")]
public class VendorsController : ControllerBase
{
    private readonly VendorService _vendorService;

    public VendorsController(VendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _vendorService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var v = await _vendorService.GetByIdAsync(id);
        if (v == null) return NotFound();
        return Ok(v);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorDto dto)
    {
        var v = await _vendorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = v.Id }, v);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateVendorDto dto)
    {
        var success = await _vendorService.UpdateAsync(id, dto);
        return success ? Ok(new { message = "Vendor details updated" }) : BadRequest();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _vendorService.DeleteAsync(id);
        return success ? Ok(new { message = "Vendor deleted" }) : NotFound();
    }
}

// ── Maintenance Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,InventoryManager")]
public class MaintenanceController : ControllerBase
{
    private readonly MaintenanceService _maintenanceService;

    public MaintenanceController(MaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _maintenanceService.GetAllAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMaintenanceDto dto)
    {
        var r = await _maintenanceService.CreateAsync(dto);
        return Ok(r);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateMaintenanceDto dto)
    {
        var success = await _maintenanceService.UpdateAsync(id, dto);
        return success ? Ok(new { message = "Maintenance record updated" }) : BadRequest();
    }
}

// ── Reports Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,InventoryManager")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("export/excel")]
    public async Task<IActionResult> ExportExcel([FromQuery] string type, [FromQuery] string? departmentId, [FromQuery] string? categoryId)
    {
        var filter = new ReportFilterDto { ReportType = type, DepartmentId = departmentId, CategoryId = categoryId };
        var fileBytes = await _reportService.ExportToExcelAsync(type, filter);
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{type}_report_{DateTime.UtcNow:yyyyMMdd}.xlsx");
    }

    [HttpGet("export/csv")]
    public async Task<IActionResult> ExportCsv([FromQuery] string type, [FromQuery] string? departmentId, [FromQuery] string? categoryId)
    {
        var filter = new ReportFilterDto { ReportType = type, DepartmentId = departmentId, CategoryId = categoryId };
        var fileBytes = await _reportService.ExportToCsvAsync(type, filter);
        return File(fileBytes, "text/csv", $"{type}_report_{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
