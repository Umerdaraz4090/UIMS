using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UIMS.API.DTOs;
using UIMS.API.Models;
using UIMS.API.Services;
using UIMS.API.Helpers;

namespace UIMS.API.Controllers;

// ── Auth Controller ──
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        var res = await _authService.LoginAsync(request.Email, request.Password, ip);
        if (res == null)
            return BadRequest(new { message = "Invalid email or password." });
        return Ok(res);
    }
}

// ── Users Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly AuditService _auditService;

    public UsersController(UserService userService, AuditService auditService)
    {
        _userService = userService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams @params)
    {
        var res = await _userService.GetAllAsync(@params);
        return Ok(res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var u = await _userService.GetByIdAsync(id);
        if (u == null) return NotFound();
        return Ok(u);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var u = await _userService.CreateAsync(dto);
        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Create User", "User", u.Id, $"Created user {u.Email}", ip);
        return CreatedAtAction(nameof(GetById), new { id = u.Id }, u);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserDto dto)
    {
        var success = await _userService.UpdateAsync(id, dto);
        if (!success) return BadRequest();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Update User", "User", id, $"Updated user {dto.Email}", ip);
        return Ok(new { message = "User updated successfully" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _userService.DeleteAsync(id);
        if (!success) return NotFound();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Delete User", "User", id, "Deleted user record", ip);
        return Ok(new { message = "User deleted successfully" });
    }
}

// ── Departments Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly DepartmentService _departmentService;
    private readonly AuditService _auditService;

    public DepartmentsController(DepartmentService departmentService, AuditService auditService)
    {
        _departmentService = departmentService;
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _departmentService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var d = await _departmentService.GetByIdAsync(id);
        if (d == null) return NotFound();
        return Ok(d);
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        var d = await _departmentService.CreateAsync(dto);
        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Create Department", "Department", d.Id, $"Created department {d.Name}", ip);
        return CreatedAtAction(nameof(GetById), new { id = d.Id }, d);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateDepartmentDto dto)
    {
        var success = await _departmentService.UpdateAsync(id, dto);
        if (!success) return BadRequest();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Update Department", "Department", id, $"Updated department {dto.Name}", ip);
        return Ok(new { message = "Department updated successfully" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _departmentService.DeleteAsync(id);
        if (!success) return NotFound();

        var actorId = User.FindFirst("userId")?.Value ?? "System";
        var actorName = User.FindFirst("fullName")?.Value ?? "System";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        await _auditService.LogAsync(actorId, actorName, "Delete Department", "Department", id, "Deleted department record", ip);
        return Ok(new { message = "Department deleted successfully" });
    }
}

// ── Categories Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _categoryService.GetAllAsync());
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        var c = await _categoryService.CreateAsync(dto);
        return Ok(c);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "SuperAdmin,InventoryManager")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateCategoryDto dto)
    {
        var success = await _categoryService.UpdateAsync(id, dto);
        return success ? Ok(new { message = "Category updated" }) : BadRequest();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _categoryService.DeleteAsync(id);
        return success ? Ok(new { message = "Category deleted" }) : NotFound();
    }
}

// ── Settings Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class SettingsController : ControllerBase
{
    private readonly SettingsService _settingsService;

    public SettingsController(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _settingsService.GetAsync());
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateSettingsDto dto)
    {
        await _settingsService.UpdateAsync(dto);
        return Ok(new { message = "Settings updated successfully" });
    }
}

// ── Notifications Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var notifs = await _notificationService.GetByUserAsync(userId);
        return Ok(notifs);
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var count = await _notificationService.GetUnreadCountAsync(userId);
        return Ok(new { count });
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkRead(string id)
    {
        await _notificationService.MarkAsReadAsync(id);
        return Ok();
    }

    [HttpPut("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        await _notificationService.MarkAllAsReadAsync(userId);
        return Ok();
    }
}

// ── Audit Controller ──
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class AuditController : ControllerBase
{
    private readonly AuditService _auditService;

    public AuditController(AuditService auditService)
    {
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaginationParams @params, [FromQuery] string? userId, [FromQuery] string? entity, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var res = await _auditService.GetAllAsync(@params, userId, entity, startDate, endDate);
        return Ok(res);
    }
}
