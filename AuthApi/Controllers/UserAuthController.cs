using AuthApi.data;
using AuthApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Text;

namespace AuthApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //baseUrl/api/Userauth
    public class UserAuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly string? _jwtKey;
        private readonly string? _jwtIssuer;
        private readonly string? _jwtAudience;
        private readonly int _jwtExpiry;

        public UserAuthController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtKey = configuration["jwt:key"];
            _jwtIssuer = configuration["jwt:Issuer"];
            _jwtAudience = configuration["jwt:Audience"];
            _jwtExpiry = int.Parse(configuration["jwt:ExpiryMinutes"]);
        }
        //baseUrl/api/UserAuth/Register
        [HttpPost("Register")]

        public async Task<IActionResult> Register([FromBody] RegisterModel registermodel)
        {
            //check data is empty or not 
            if (registermodel == null
                || string.IsNullOrEmpty(registermodel.Name)
                || string.IsNullOrEmpty(registermodel.Email)
                || string.IsNullOrEmpty(registermodel.Password))
            {
                return BadRequest("Invaild Registration Details");
            }
            // check user is exting in database 
            var existinguser = await _userManager.FindByEmailAsync(registermodel.Email);

            if (existinguser != null)
            {
                //Coflict is used to bad request  it show there is Current user exits 

                return Conflict("Email alraedy Exits");
            }

            var user = new ApplicationUser
            {
                UserName = registermodel.Email,
                Email = registermodel.Email,
                Name = registermodel.Name,
            };
            //data save in database
            var result = await _userManager.CreateAsync(user, registermodel.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }
            return Ok("User Created Sucessfully");
        }

        [HttpPost("Login")]

        public async Task<IActionResult> Login([FromBody] LoginModel loginmodel)
        {
            var user = await _userManager.FindByEmailAsync(loginmodel.Email);
            if (user == null)
            {
                return Unauthorized(new { sucess = false, message = "Invaild Usename or password" });
            }

           var result= await _signInManager.CheckPasswordSignInAsync(user, loginmodel.Password, false);

            if (!result.Succeeded)
            {
                return Unauthorized(new { sucess = false, message = "Invaild   password" });
            }

            var token = GenerateJWTToken(user);

            return Ok(new { sucess = true,token});
        }


        [HttpPost("Logout")]

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok("User Logged out Successfully");
        }

        private string GenerateJWTToken(ApplicationUser obj)
        {
            var claims = new[]
            { 
                //Sub is claims it is inbuilts in csharp
                //JwtRegisteredClaimNames also default in csharp
              new Claim(JwtRegisteredClaimNames.Sub , obj.Id),
              new Claim(JwtRegisteredClaimNames.Email , obj.Email),
              // when we token disable so we disable here  but you need to know id for token 
              new Claim(JwtRegisteredClaimNames.Jti , Guid.NewGuid().ToString()),
              // when we clims pass here 
              new Claim("Name", obj.Name),


            };

            //_jwtKey key above mention we declare that 
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));// security key convert in bytes
            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            //return "sshdhdgfhsd";


            //token generate
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddMinutes(_jwtExpiry),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);

        }



    }
}



