using Microsoft.AspNetCore.Mvc;
using OGLH.Api.DTOs.Auth;
using OGLH.Application.DTOs;
using OGLH.Application.Interfaces;
using OGLH.Shared.Exceptions;
using System.Threading.Tasks;

namespace OGLH.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService) => _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterRequest req)
        {
            // map API DTO -> Application DTO
            var appDto = new UserRegisterDto
            {
                Username = req.Username,
                Email = req.Email,
                Password = req.Password
            };

            try
            {
                var res = await _userService.RegisterAsync(appDto);
                return CreatedAtAction(nameof(Register), new { email = res.Email }, res);
            }
            catch (ApplicationException ex)
            {
                throw new ApiException(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginRequest req)
        {
            var appDto = new UserLoginDto
            {
                Email = req.Email,
                Password = req.Password
            };

            try
            {
                var res = await _userService.LoginAsync(appDto);
                return Ok(res);
            }
            catch (ApplicationException ex)
            {
                throw new ApiException(ex.Message, 401);
            }
        }
    }
}
