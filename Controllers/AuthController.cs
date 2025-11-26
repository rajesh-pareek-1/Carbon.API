using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Carbon.API.Domain.Entities;
using Carbon.API.Application.DTOs;
using Carbon.API.Application.Interfaces.Repositories;
using Carbon.API.Domain.Common.Constants;
using Carbon.API.Domain.Common.Messages;

namespace Carbon.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<AppUser> userManager, ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var user = new AppUser
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Username,
                DisplayName = registerRequestDto.Username.Split('@')[0]
            };

            var creationResult = await userManager.CreateAsync(user, registerRequestDto.Password);
            if (!creationResult.Succeeded)
                return BadRequest(creationResult.Errors);

            var roleResult = await userManager.AddToRoleAsync(user, RoleConstants.UserRoleName);
            if (!roleResult.Succeeded)
                return BadRequest(roleResult.Errors);

            return Ok(ValidationMessages.UserRegistered);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);
            if (user is null || !await userManager.CheckPasswordAsync(user, loginRequestDto.Password))
                return BadRequest(ValidationMessages.InvalidCredentials);

            var roles = await userManager.GetRolesAsync(user);
            var token = tokenRepository.CreateJWTToken(user, [.. roles]);

            var response = new LoginResponseDto
            {
                JwtToken = token,
                UserId = user.Id,
                Role = roles.FirstOrDefault() ?? RoleConstants.UserRoleName
            };

            return Ok(response);
        }
    }
}
