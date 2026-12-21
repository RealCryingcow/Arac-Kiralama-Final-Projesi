using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralamaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        protected string? UserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        protected string UserName => User.FindFirst("fullName")?.Value ?? User.Identity?.Name ?? "Panel";

        protected IActionResult Fail(string message) => BadRequest(new { message });

        protected IActionResult Fail(IdentityResult result) => BadRequest(new { message = string.Join(" ", result.Errors.Select(e => e.Description)) });

        protected IActionResult Done(string message, object? data = null) => Ok(new { message, data });
    }
}
