using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LLoSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace LLoSystem.Controllers;

public class LLOController : Controller
{
    private LLOActivityDbContext? _context;

    public LLOController()
    {
    }

    private LLOActivityDbContext GetContext()
    {
        _context ??= HttpContext.RequestServices.GetService<LLOActivityDbContext>()!;
        return _context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult HostAdd()
    {
        return View();
    }

    public IActionResult HostLogin()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> HostLogin([FromBody] HostLoginRequest request)
    {
        try
        {
            var context = GetContext();
            var sponsor = await context.主办方.FirstOrDefaultAsync(s => s.Username == request.Username);

            if (sponsor == null)
            {
                return Json(new { success = false, message = "用户名不存在" });
            }

            var passwordHash = HashPassword(request.Password);
            if (sponsor.PasswordHash != passwordHash)
            {
                return Json(new { success = false, message = "密码错误" });
            }

            HttpContext.Session.SetString("SponsorId", sponsor.SponsorId.ToString());
            HttpContext.Session.SetString("SponsorName", sponsor.Name);
            HttpContext.Session.SetString("Username", sponsor.Username);

            return Json(new { success = true, message = "登录成功", redirectUrl = "/LLO/HostAddActivity" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> HostAdd([FromBody] HostAddRequest request)
    {
        try
        {
            var context = GetContext();

            var existingUser = await context.主办方.FirstOrDefaultAsync(s => s.Username == request.Username);
            if (existingUser != null)
            {
                return Json(new { success = false, message = "用户名已存在" });
            }

            var region = await context.地区.FirstOrDefaultAsync(r => r.RegionName == request.RegionName);
            if (region == null)
            {
                region = new 地区
                {
                    RegionName = request.RegionName,
                    SystemId = 1
                };
                context.地区.Add(region);
                await context.SaveChangesAsync();
            }

            var sponsor = new 主办方
            {
                Name = request.Name,
                Username = request.Username,
                PasswordHash = HashPassword(request.Password),
                Position = request.Position,
                Phone = request.Phone,
                ContactAddress = request.ContactAddress,
                RegionId = region.RegionId
            };

            context.主办方.Add(sponsor);
            await context.SaveChangesAsync();

            return Json(new { success = true, message = "注册成功" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}

public class HostAddRequest
{
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public string? ContactAddress { get; set; }
    public string RegionName { get; set; } = string.Empty;
}

public class HostLoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
