using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Recipe.API.Services;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Recipe.API.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IUserService _userService;

        public class AuthenticationRequestBody
        {
            [Required]
            [StringLength(50, MinimumLength = 3)]
            public string? Username { get; set; }
            [Required]
            [StringLength(50, MinimumLength = 6)]
            public string? Password { get; set; }
        }

        public class AuthenticationResponse
        {
            public string Token { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
            public string TokenType { get; set; } = "Bearer";

        }

        private class RecipeInfoUser
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }

            public RecipeInfoUser(
                int userId,
                string username,
                string firstName,
                string lastName)
            {
                UserId = userId;
                Username = username;
                FirstName = firstName;
                LastName = lastName;
            }
        }

        public AuthenticationController(
            IConfiguration configuration, 
            ILogger<AuthenticationController> logger,
            IUserService userService)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        }

        [HttpPost("authenticate")]
        public async Task<ActionResult<AuthenticationResponse>> Authenticate(AuthenticationRequestBody authenticationRequestBody)
        {
            ////step 1: Validate the user credentials
            //var user = ValidateUserCredentials(
            //    authenticationRequestBody.Username, 
            //    authenticationRequestBody.Password);

            //if (user == null)
            //{
            //    return Unauthorized();
            //}

            ////step 2: Create the JWT token
            //var securityKey = new SymmetricSecurityKey(
            //    Convert.FromBase64String(_configuration["Authentication:SecretForKey"]));
            //var signingCredentials = new SigningCredentials(
            //    securityKey, SecurityAlgorithms.HmacSha256);

            //var claimsForToken = new List<Claim>();
            //claimsForToken.Add(new Claim("sub", user.UserId.ToString()));
            //claimsForToken.Add(new Claim("given_name", user.FirstName));
            //claimsForToken.Add(new Claim("family_name", user.LastName));

            //var jwtSecurityToken = new JwtSecurityToken(
            //    _configuration["Authentication:Issuer"],
            //    _configuration["Authentication:Audience"],
            //    claimsForToken,
            //    DateTime.UtcNow,
            //    DateTime.UtcNow.AddMinutes(30),
            //    signingCredentials);

            //var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

            ////step 3: Return the token
            //return Ok(tokenToReturn);
            ////could return this as json object for easier handling in react app
            ////return Ok(new { token = tokenToReturn });
            ///
           
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(authenticationRequestBody.Username) ||
                    string.IsNullOrWhiteSpace(authenticationRequestBody.Password))
                {
                    return BadRequest("Username and password are required.");
                }

                _logger.LogInformation("Authentication attempt for user: {Username}", authenticationRequestBody.Username);

                // Step 1: Validate the user credentials
                var user = await _userService.ValidateUserAsync(
                    authenticationRequestBody.Username,
                    authenticationRequestBody.Password);

                if (user == null)
                {
                    _logger.LogWarning("Failed authentication attempt for user: {Username}", authenticationRequestBody.Username);
                    return Unauthorized("Invalid username or password.");
                }

                // Step 2: Create the JWT token
                var secretKey = _configuration["Authentication:SecretForKey"];

                if (string.IsNullOrEmpty(secretKey))
                {
                    _logger.LogError("JWT secret key is not configured");
                    return StatusCode(500, "Authentication configuration error.");
                }

                var securityKey = new SymmetricSecurityKey(Convert.FromBase64String(secretKey));
                var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claimsForToken = new List<Claim>
                {
                    new Claim("sub", user.Id.ToString()),
                    new Claim("given_name", user.FirstName),
                    new Claim("family_name", user.LastName),
                    new Claim("username", user.Username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Unique token identifier
                };

                var expirationTime = DateTime.UtcNow.AddMinutes(30);

                var jwtSecurityToken = new JwtSecurityToken(
                    _configuration["Authentication:Issuer"],
                    _configuration["Authentication:Audience"],
                    claimsForToken,
                    DateTime.UtcNow,
                    expirationTime,
                    signingCredentials);

                var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

                _logger.LogInformation("Successfully authenticated user: {Username}", user.Username);

                // Step 3: Return the token in a structured format
                return Ok(new AuthenticationResponse
                {
                    Token = tokenToReturn,
                    ExpiresAt = expirationTime,
                    TokenType = "Bearer"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during authentication for user: {Username}",
                    authenticationRequestBody?.Username ?? "Unknown");
                return StatusCode(500, "An error occurred during authentication.");
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(UserRegistrationRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var user = await _userService.CreateUserAsync(
                    request.Username!,
                    request.Password!,
                    request.FirstName!,
                    request.LastName!,
                    request.Email!);

                return Ok(new { message = "User created successfully.", userId = user.Id });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "User registration failed for username: {Username}", request.Username);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during user registration for username: {Username}",
                    request.Username);
                return StatusCode(500, "An error occurred during user registration.");
            }
        }

        public class UserRegistrationRequest
        {
            [Required]
            [StringLength(50, MinimumLength = 3)]
            public string? Username { get; set; }
            [Required]
            [StringLength(50, MinimumLength = 6)]
            public string? Password { get; set; }
            [Required]
            [StringLength(50, MinimumLength = 1)]
            public string? FirstName { get; set; }
            [Required]
            [StringLength(50, MinimumLength = 1)]
            public string? LastName { get; set; }
            [EmailAddress]
            public string? Email { get; set; }
        }

        //private RecipeInfoUser ValidateUserCredentials(string? username, string? password)
        //{
        //    return new RecipeInfoUser(
        //        userId: 1,
        //        username ?? "",
        //        firstName: "Rob",
        //        lastName: "Hutton"
        //    );

        //    throw new NotImplementedException();
        //}
    }
}
