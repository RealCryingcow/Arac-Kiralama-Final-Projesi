using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AracKiralamaAPI.DTOs;
using AracKiralamaAPI.Hubs;
using AracKiralamaAPI.Models;
using AracKiralamaAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AracKiralamaAPI.Controllers
{
    public class AuthController : BaseController
    {
        private readonly UserRepository _userRepository;
        private readonly JwtConfig _jwtConfig;
        private readonly IHubContext<AdminHub> _hub;

        public AuthController(UserRepository userRepository, IOptions<JwtConfig> jwtConfig, IHubContext<AdminHub> hub)
        {
            _userRepository = userRepository;
            _jwtConfig = jwtConfig.Value;
            _hub = hub;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto.BirthDate > DateTime.Today.AddYears(-18))
                return Fail("Üye olmak için 18 yaşından büyük olmalısınız.");
            if (dto.LicenseDate > DateTime.Today)
                return Fail("Ehliyet tarihi gelecekte olamaz.");
            if (await _userRepository.GetByEmailAsync(dto.Email) != null)
                return Fail("Bu e-posta adresi zaten kayıtlı.");

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName.Trim(),
                PhoneNumber = dto.PhoneNumber,
                BirthDate = dto.BirthDate,
                LicenseDate = dto.LicenseDate,
                DriverLicenseNo = dto.DriverLicenseNo
            };

            var result = await _userRepository.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return Fail(result);

            await _userRepository.AddToRoleAsync(user, RoleNames.Member);
            await _hub.Notify("NewUser", new { name = user.FullName, email = user.Email, time = DateTime.Now.ToString("HH:mm") });

            return Ok(await CreateToken(user));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return Unauthorized(new { message = "E-posta veya şifre hatalı." });

            if (await _userRepository.IsLockedOutAsync(user))
            {
                return Unauthorized(new
                {
                    message = user.LockoutEnd.HasValue && user.LockoutEnd.Value.Year > 3000
                        ? "Hesabınız yönetici tarafından askıya alınmıştır."
                        : "Çok fazla hatalı deneme yaptınız. Lütfen birkaç dakika sonra tekrar deneyin."
                });
            }

            if (!await _userRepository.CheckPasswordAsync(user, dto.Password))
            {
                await _userRepository.AccessFailedAsync(user);
                return Unauthorized(new { message = "E-posta veya şifre hatalı." });
            }

            await _userRepository.ResetAccessFailedAsync(user);
            return Ok(await CreateToken(user));
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await _userRepository.GetByIdAsync(UserId!);
            if (user == null)
                return Unauthorized();

            return Ok(new ProfileDto
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate,
                LicenseDate = user.LicenseDate,
                DriverLicenseNo = user.DriverLicenseNo,
                Address = user.Address,
                CreatedAt = user.CreatedAt,
                Roles = (await _userRepository.GetRolesAsync(user)).ToList()
            });
        }

        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMe([FromBody] ProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(UserId!);
            if (user == null)
                return Unauthorized();

            user.FullName = dto.FullName.Trim();
            user.PhoneNumber = dto.PhoneNumber;
            user.BirthDate = dto.BirthDate;
            user.LicenseDate = dto.LicenseDate;
            user.DriverLicenseNo = dto.DriverLicenseNo;
            user.Address = dto.Address;
            user.UpdatedAt = DateTime.Now;

            var result = await _userRepository.UpdateAsync(user);
            return result.Succeeded ? Done("Profil bilgileriniz güncellendi.") : Fail(result);
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var user = await _userRepository.GetByIdAsync(UserId!);
            if (user == null)
                return Unauthorized();

            var result = await _userRepository.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            return result.Succeeded ? Done("Şifreniz değiştirildi.") : Fail(result);
        }

        private async Task<TokenDto> CreateToken(AppUser user)
        {
            var roles = await _userRepository.GetRolesAsync(user);
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new("fullName", user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Secret));
            var expires = DateTime.UtcNow.AddMinutes(_jwtConfig.ExpirationInMinutes);
            var token = new JwtSecurityToken(
                issuer: _jwtConfig.Issuer,
                audience: _jwtConfig.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new TokenDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expires,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList()
            };
        }
    }
}
