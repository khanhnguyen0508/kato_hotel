using hotelWeb.BusinessLogic;
using hotelWeb.BusinessLogic.Interfaces;
using hotelWeb.Controllers.Base;
using hotelWeb.Model.Data;
using hotelWeb.Model.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Manager")]
[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService, JwtService jwtService) : BaseController<User, IUserService>(userService)
{
    private readonly IUserService _userSevice = userService;
    private readonly JwtService _jwtService = jwtService;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userSevice.Login(request.Email, request.Password);

        if (user == null)
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng!" });

        var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email, user.Role?.Name ?? "User");

        return Ok("Bearer " + token);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var user = await _userSevice.Resigter(request);

        if (user == null)
            return BadRequest(new { message = "Email đã tồn tại!" });

        var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email, user.Role?.Name ?? "User");

        return Ok(user);
    }


    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

}
