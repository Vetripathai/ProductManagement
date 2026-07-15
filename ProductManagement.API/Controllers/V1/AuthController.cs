using Asp.Versioning;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application.Auth;
using ProductManagement.Application.Services.Interfaces;
using LoginRequest = ProductManagement.Application.Auth.LoginRequest;

namespace ProductManagement.API.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;

        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            // Temporary hardcoded user
            if (request.Username != "admin" || request.Password != "password")
            {
                return Unauthorized(new
                {
                    Message = "Invalid username or password."
                });
            }

            var token = _jwtService.GenerateToken(request.Username);

            return Ok(new LoginResponse
            {
                Token = token
            });
        }
    }
}
