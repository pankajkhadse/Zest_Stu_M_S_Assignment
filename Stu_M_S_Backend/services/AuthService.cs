//using Authentication.Entities;
//using Authentication.Model;
//using Microsoft.EntityFrameworkCore;
//using Authentication.Data;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Diagnostics;

//namespace Authentication.Services
//{
//    public class AuthService : IAuthService
//    {
//        private readonly MyDbContext _dbContext;
//        private readonly IConfiguration _configuration;
//        public AuthService(MyDbContext dbContext, IConfiguration configuration)
//        {
//            _dbContext = dbContext;
//            _configuration = configuration;
//        }
//        public async Task<RegisterResponseDTO> RegisterAsync(UserDTO request)
//        {

//            if (await _dbContext.Users.AnyAsync(n => n.UserName == request.UserName))
//            {
//                return new RegisterResponseDTO
//                {

//                    Success = false,
//                    Message = "User Name is Already exist"
//                };
//            }
//            var user = new User
//            {
//                UserName = request.UserName,
//                Role = request.Role,
//            };

//            user.HashPassword = new PasswordHasher<User>()
//                .HashPassword(user, request.Password);

//            _dbContext.Users.Add(user);
//            await _dbContext.SaveChangesAsync();

//            return new RegisterResponseDTO { 
//            Success = true,
//            Message = "Register successfully",
//            UserName = request.UserName,
//            Role = request.Role
//            };

//        }


//        public async Task<LoginResponseDTO> LoginAsync(UserLoginRequestDTO request)
//        {


//            User? user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserName == request.UserName);
//            if (user == null)
//            {
//                return new LoginResponseDTO
//                {
//                    Success = false,
//                    Message = "User Not Found!",

//                };
//            }

//            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.HashPassword, request.Password) == PasswordVerificationResult.Failed)
//            {
//                return new LoginResponseDTO
//                {
//                    Success = false,
//                    Message = "Password Not Match!",

//                };
//            }
//            string token = CreateToken(user);
//            return new LoginResponseDTO
//            {
//                Success = true,
//                Message = "Login Success!",
//                Token = token,
//                UserName = user.UserName,



//            };
//        }

//        private string CreateToken(User user)
//        {
//            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.UserName),new Claim(ClaimTypes.Role, user.Role.ToString()) };
//            var key = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
//            var tokenDescriptor = new JwtSecurityToken(
//                issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
//                audience: _configuration.GetValue<string>("AppSettings:Audience"),
//                claims: claims,
//                expires: DateTime.UtcNow.AddDays(1),
//                signingCredentials: creds);

//            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

//        }
//    }
//}


using Authentication.Entities;
using Authentication.Model;
using Microsoft.EntityFrameworkCore;
using Authentication.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Authentication.Models.Request;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Authentication.Services
{
    public class AuthService : IAuthService
    {
        private readonly MyDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public AuthService(MyDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        // ============================================
        // REGISTER - Always creates Admin users
        // ============================================
        public async Task<RegisterResponseDTO> RegisterAsync(RegisterDTO request)
        {
            // Check if username exists
            if (await _dbContext.Users.AnyAsync(n => n.UserName == request.UserName))
            {
                return new RegisterResponseDTO
                {
                    Success = false,
                    Message = "Username already exists"
                };
            }

            // ✅ Create user with Admin role (ignore request.Role)
            var user = new User
            {
                Id = Guid.NewGuid(),
                UserName = request.UserName,
                Role = User.ERole.Admin, // ✅ Always Admin
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Hash password
            user.HashPassword = new PasswordHasher<User>()
                .HashPassword(user, request.Password);

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();

            return new RegisterResponseDTO
            {
                Success = true,
                Message = "Registration successful",
                UserName = user.UserName,
                Email  = user.Email,
                Role = user.Role, // ✅ Always Admin
                CreatedAt = user.CreatedAt
            };
        }

        // ============================================
        // LOGIN
        // ============================================
        public async Task<LoginResponseDTO> LoginAsync(UserLoginRequestDTO request)
        {
            // Find user
            User? user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.UserName == request.UserName && !u.IsDeleted);

            if (user == null)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Invalid username or password"
                };
            }

            // Verify password
            if (new PasswordHasher<User>().VerifyHashedPassword(
                user, user.HashPassword, request.Password) == PasswordVerificationResult.Failed)
            {
                return new LoginResponseDTO
                {
                    Success = false,
                    Message = "Invalid username or password"
                };
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            // Generate token
            string token = CreateToken(user);

            return new LoginResponseDTO
            {
                Success = true,
                Message = "Login successful",
                Token = token,
                UserName = user.UserName,
                Role = user.Role, // ✅ Returns Admin role
                ExpiresAt = DateTime.UtcNow.AddDays(1),
                LastLoginAt = user.LastLoginAt
            };
        }
        // ✅ IMPLEMENTED: Check if user exists
        // ============================================
        public async Task<bool> UserExistsAsync(string userName)
        {
            return await _dbContext.Users
                .AnyAsync(u => u.UserName == userName && !u.IsDeleted);
        }

        // ✅ IMPLEMENTED: Get user by ID
        // ============================================
        public async Task<User> GetUserByIdAsync(Guid userId)
        {
            return await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        }
        // ============================================
        // CREATE JWT TOKEN
        // ============================================
        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.GetValue<string>("AppSettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("AppSettings:Issuer"),
                audience: _configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}