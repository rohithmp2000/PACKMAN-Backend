using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIS_API.DTOs.APIResponseDTO;
using MIS_API.Repos.CommonRepository;
using PackmanOrderApi.DTOs.AuthDTO;
using PackmanOrderApi.Repos.IRepository;
using PackmanOrderApi.Services;

namespace PackmanOrderApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : Controller
{
    private readonly IAuthRepository _authRepository;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(IAuthRepository authRepository, JwtTokenService jwtTokenService)
    {
        _authRepository = authRepository;
        _jwtTokenService = jwtTokenService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult> Login([FromBody] LoginRequestDTO request)
    {
        try
        {
            var username = request.Username.Trim();
            var user = await _authRepository.GetUserByUsernameAsync(username);

            if (user is null || !_authRepository.VerifyPassword(user, request.Password))
            {
                return Unauthorized(new APIResponse<object>
                {
                    statusCode = HttpStatusCode.Unauthorized,
                    isSuccess = false,
                    message = "Invalid username or password.",
                    errorMessages = new List<string> { "Invalid username or password." }
                });
            }

            var token = _jwtTokenService.GenerateToken(user);
            var response = new LoginResponseDTO
            {
                Token = token,
                User = new UserResponseDTO
                {
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role
                }
            };

            return ApiResponseRepository.CreateResponse(response, HttpStatusCode.OK, successMessage: "Login successful.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult> Me()
    {
        try
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out var userId))
            {
                return Unauthorized(new APIResponse<object>
                {
                    statusCode = HttpStatusCode.Unauthorized,
                    isSuccess = false,
                    errorMessages = new List<string> { "Invalid user token." }
                });
            }

            var user = await _authRepository.GetUserByIdAsync(userId);
            return ApiResponseRepository.CreateResponse(user, HttpStatusCode.OK, "User not found.");
        }
        catch (Exception ex)
        {
            return ApiResponseRepository.CreateResponse<object>(null, HttpStatusCode.BadRequest, ex.Message);
        }
    }
}
