using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using QRCoder;
using System.Text.RegularExpressions;
using UIMS.API.Configuration;
using UIMS.API.DTOs;
using UIMS.API.Helpers;
using UIMS.API.Hubs;
using UIMS.API.Models;

namespace UIMS.API.Services;

// ── QR Code Service ──
public class QrCodeService
{
    public string GenerateQrCodeBase64(string data)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        var qrCodeImage = qrCode.GetGraphic(20);
        return Convert.ToBase64String(qrCodeImage);
    }
}

// ── Settings Service ──
public class SettingsService
{
    private readonly IMongoCollection<Settings> _settings;

    public SettingsService(IMongoDatabase database)
    {
        _settings = database.GetCollection<Settings>("Settings");
    }

    public async Task<Settings> GetAsync()
    {
        var settings = await _settings.Find(_ => true).FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new Settings();
            await _settings.InsertOneAsync(settings);
        }
        return settings;
    }

    public async Task UpdateAsync(UpdateSettingsDto dto)
    {
        var settings = await GetAsync();
        settings.UniversityName = dto.UniversityName;
        settings.Logo = dto.Logo;
        settings.Theme = dto.Theme;
        settings.EmailSettings = dto.EmailSettings;
        settings.DefaultCurrency = dto.DefaultCurrency;
        settings.LowStockThreshold = dto.LowStockThreshold;
        await _settings.ReplaceOneAsync(s => s.Id == settings.Id, settings);
    }
}

// ── Audit Service ──
public class AuditService
{
    private readonly IMongoCollection<AuditLog> _logs;

    public AuditService(IMongoDatabase database)
    {
        _logs = database.GetCollection<AuditLog>("AuditLogs");
    }

    public async Task LogAsync(string? userId, string userName, string action, string entity, string entityId, string details, string ipAddress)
    {
        var log = new AuditLog
        {
            UserId = userId,
            UserName = string.IsNullOrEmpty(userName) ? "System" : userName,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Details = details,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };
        await _logs.InsertOneAsync(log);
    }

    public async Task<PagedResult<AuditLog>> GetAllAsync(PaginationParams @params, string? userId, string? entity, DateTime? startDate, DateTime? endDate)
    {
        var filterBuilder = Builders<AuditLog>.Filter;
        var filter = filterBuilder.Empty;

        if (!string.IsNullOrEmpty(userId))
            filter &= filterBuilder.Eq(l => l.UserId, userId);
        if (!string.IsNullOrEmpty(entity))
            filter &= filterBuilder.Eq(l => l.Entity, entity);
        if (startDate.HasValue)
            filter &= filterBuilder.Gte(l => l.Timestamp, startDate.Value);
        if (endDate.HasValue)
            filter &= filterBuilder.Lte(l => l.Timestamp, endDate.Value);

        var total = await _logs.CountDocumentsAsync(filter);
        var items = await _logs.Find(filter)
            .SortByDescending(l => l.Timestamp)
            .Skip((@params.PageNumber - 1) * @params.PageSize)
            .Limit(@params.PageSize)
            .ToListAsync();

        return new PagedResult<AuditLog>(items, total, @params.PageNumber, @params.PageSize);
    }
}

// ── Notification Service ──
public class NotificationService
{
    private readonly IMongoCollection<Notification> _notifications;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IMongoDatabase database, IHubContext<NotificationHub> hubContext)
    {
        _notifications = database.GetCollection<Notification>("Notifications");
        _hubContext = hubContext;
    }

    public async Task<List<Notification>> GetByUserAsync(string userId)
    {
        return await _notifications.Find(n => n.UserId == userId)
            .SortByDescending(n => n.CreatedAt)
            .Limit(50)
            .ToListAsync();
    }

    public async Task CreateAsync(string? userId, string title, string message, NotificationType type, string link = "")
    {
        var notif = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            Link = link,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        await _notifications.InsertOneAsync(notif);

        if (!string.IsNullOrEmpty(userId))
        {
            await _hubContext.Clients.Group(userId).SendAsync("ReceiveNotification", new NotificationResponseDto
            {
                Id = notif.Id!,
                UserId = notif.UserId,
                Title = notif.Title,
                Message = notif.Message,
                Type = notif.Type,
                IsRead = notif.IsRead,
                Link = notif.Link,
                CreatedAt = notif.CreatedAt
            });
        }
        else
        {
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notif);
        }
    }

    public async Task MarkAsReadAsync(string id)
    {
        await _notifications.UpdateOneAsync(n => n.Id == id, Builders<Notification>.Update.Set(n => n.IsRead, true));
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        await _notifications.UpdateManyAsync(n => n.UserId == userId, Builders<Notification>.Update.Set(n => n.IsRead, true));
    }

    public async Task<long> GetUnreadCountAsync(string userId)
    {
        return await _notifications.CountDocumentsAsync(n => n.UserId == userId && !n.IsRead);
    }
}

// ── Auth Service ──
public class AuthService
{
    private readonly IMongoCollection<User> _users;
    private readonly JwtSettings _jwtSettings;

    public AuthService(IMongoDatabase database, IOptions<JwtSettings> jwtSettings)
    {
        _users = database.GetCollection<User>("Users");
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponse?> LoginAsync(string email, string password, string ipAddress)
    {
        var user = await _users.Find(u => u.Email == email && u.IsActive).FirstOrDefaultAsync();
        if (user == null || !PasswordHelper.VerifyPassword(password, user.PasswordHash))
            return null;

        user.LastLogin = DateTime.UtcNow;
        user.LoginHistory.Add(new LoginEntry { Date = DateTime.UtcNow, IpAddress = ipAddress });
        if (user.LoginHistory.Count > 10) user.LoginHistory.RemoveAt(0);

        await _users.ReplaceOneAsync(u => u.Id == user.Id, user);

        var token = JwtHelper.GenerateToken(user, _jwtSettings);

        return new AuthResponse
        {
            Token = token,
            User = new UserResponseDto
            {
                Id = user.Id!,
                EmployeeId = user.EmployeeId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                DepartmentId = user.DepartmentId,
                Phone = user.Phone,
                Avatar = user.Avatar,
                IsActive = user.IsActive,
                LastLogin = user.LastLogin
            }
        };
    }
}

// ── User Service ──
public class UserService
{
    private readonly IMongoCollection<User> _users;
    private readonly IMongoCollection<Department> _departments;

    public UserService(IMongoDatabase database)
    {
        _users = database.GetCollection<User>("Users");
        _departments = database.GetCollection<Department>("Departments");
    }

    public async Task<PagedResult<UserResponseDto>> GetAllAsync(PaginationParams @params)
    {
        var total = await _users.CountDocumentsAsync(_ => true);
        var users = await _users.Find(_ => true)
            .Skip((@params.PageNumber - 1) * @params.PageSize)
            .Limit(@params.PageSize)
            .ToListAsync();

        var dtos = new List<UserResponseDto>();
        foreach (var u in users)
        {
            string? deptName = null;
            if (!string.IsNullOrEmpty(u.DepartmentId))
            {
                var d = await _departments.Find(dep => dep.Id == u.DepartmentId).FirstOrDefaultAsync();
                deptName = d?.Name;
            }

            dtos.Add(new UserResponseDto
            {
                Id = u.Id!,
                EmployeeId = u.EmployeeId,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                DepartmentId = u.DepartmentId,
                DepartmentName = deptName,
                Phone = u.Phone,
                Avatar = u.Avatar,
                IsActive = u.IsActive,
                LastLogin = u.LastLogin
            });
        }

        return new PagedResult<UserResponseDto>(dtos, total, @params.PageNumber, @params.PageSize);
    }

    public async Task<UserResponseDto?> GetByIdAsync(string id)
    {
        var u = await _users.Find(usr => usr.Id == id).FirstOrDefaultAsync();
        if (u == null) return null;

        string? deptName = null;
        if (!string.IsNullOrEmpty(u.DepartmentId))
        {
            var d = await _departments.Find(dep => dep.Id == u.DepartmentId).FirstOrDefaultAsync();
            deptName = d?.Name;
        }

        return new UserResponseDto
        {
            Id = u.Id!,
            EmployeeId = u.EmployeeId,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role,
            DepartmentId = u.DepartmentId,
            DepartmentName = deptName,
            Phone = u.Phone,
            Avatar = u.Avatar,
            IsActive = u.IsActive,
            LastLogin = u.LastLogin
        };
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = PasswordHelper.HashPassword(dto.Password),
            Role = dto.Role,
            DepartmentId = dto.DepartmentId,
            Phone = dto.Phone,
            EmployeeId = dto.EmployeeId,
            IsActive = true
        };

        await _users.InsertOneAsync(user);
        return (await GetByIdAsync(user.Id!))!;
    }

    public async Task<bool> UpdateAsync(string id, UpdateUserDto dto)
    {
        var filter = Builders<User>.Filter.Eq(u => u.Id, id);
        var update = Builders<User>.Update
            .Set(u => u.FullName, dto.FullName)
            .Set(u => u.Email, dto.Email)
            .Set(u => u.Role, dto.Role)
            .Set(u => u.DepartmentId, dto.DepartmentId)
            .Set(u => u.Phone, dto.Phone)
            .Set(u => u.EmployeeId, dto.EmployeeId)
            .Set(u => u.IsActive, dto.IsActive)
            .Set(u => u.UpdatedAt, DateTime.UtcNow);

        var res = await _users.UpdateOneAsync(filter, update);
        return res.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var res = await _users.DeleteOneAsync(u => u.Id == id);
        return res.DeletedCount > 0;
    }
}
