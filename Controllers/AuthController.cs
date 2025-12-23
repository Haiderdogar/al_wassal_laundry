using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.Data;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Controllers
{
    // DTO class for Google login request
    public class GoogleLoginRequest
    {
        public string IdToken { get; set; } = "";
    }

    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly GoogleAuthService _googleService;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext db, GoogleAuthService googleService, JwtService jwt)
        {
            _db = db;
            _googleService = googleService;
            _jwtService = jwt;
        }

        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            string idToken = request.IdToken;

            // Validate Google token
            var payload = await _googleService.ValidateToken(idToken);

            // Check if user exists
            var user = await _db.Users
                .FirstOrDefaultAsync(x => x.GoogleId == payload.Subject);

            // Create new user if doesn't exist
            if (user == null)
            {
                user = new AppUser()
                {
                    GoogleId = payload.Subject,
                    Name = payload.Name,
                    Email = payload.Email,
                    PhotoUrl = payload.Picture
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }

            // Generate JWT for mobile app
            string token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                user
            });
        }
    }
}
