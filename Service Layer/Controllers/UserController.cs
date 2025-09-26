using Domain_Entities_Layer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repository_Layer.UnitOfWork;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Service_Layer.Data_Transfer_Objects;
using Microsoft.AspNetCore.Http;
using System.Numerics;
using Microsoft.AspNetCore.Authorization;
using Service_Layer.Extensions;
using Service_Layer.Services;
using AutoMapper;

namespace Service_Layer.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : BaseController
    {
        private readonly IConfiguration _config;
        private readonly IAuditLogService _auditLogService;
        private readonly IMapper _mapper;

        public UserController(IUnitOfWork unitOfWork, IConfiguration config, IAuditLogService auditLogService, IMapper mapper) : base(unitOfWork)
        {
            _config = config;
            _auditLogService = auditLogService;
            _mapper = mapper;
        }

        // POST: api/users/signup
        [HttpPost("signup")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> SignUp([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(BadRequest(ModelState));
     
            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var existingUser = (_unitOfWork.userRepository.FindByCondition(u => u.Email == dto.Email).FirstOrDefault());
            if (existingUser != null)
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(BadRequest("Email is already registered."));

            var user = _mapper.Map<User>(dto);
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _unitOfWork.userRepository.Add(user);

            _auditLogService.LogAction(callerId, null, $"User {user.UserId} Signed Up");

            await _unitOfWork.SaveChangesAsync();

            var token = GenerateJwtToken(user);

            return await System.Threading.Tasks.Task.FromResult<IActionResult>(Ok(new { token, message = "User registered successfully" }));

        }

        [HttpGet("getUsers")]
        [Authorize(Roles = "Owner")]
        public IActionResult GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = _unitOfWork.userRepository.GetAll().AsQueryable();

            if (query == null)
            {
                return NotFound();
            }

            var result = query.ToPagedResult(page, pageSize);

            return Ok(result);
        }
     
        // POST: api/users/signin
        [AllowAnonymous]
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(BadRequest(ModelState));
 
            var user = _unitOfWork.userRepository.FindByCondition(u => u.Email == dto.Email).FirstOrDefault();
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password.Trim()))
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status401Unauthorized, new { message = "Invalid email or password." }));

            var token = GenerateJwtToken(user);

            _auditLogService.LogAction(user.UserId, null, $"User {user.UserId} Signed In");

            return await System.Threading.Tasks.Task.FromResult<IActionResult>(Ok(new { token }));
        }

        [HttpGet("getUser/{id}")]
        [Authorize(Roles = "Owner")]  // only Owner can access
        public IActionResult GetUser(int id)
        {
            var user = _unitOfWork.userRepository.GetById(id);
            if (user == null)
                return NotFound(new { message = "User does not exist" });

            return Ok(user);
        }


        // POST: api/users/update
        [HttpPost("update")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update([FromBody] UpdateDto dto)
        {
            if (!ModelState.IsValid)
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(BadRequest(ModelState));

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var user = _unitOfWork.userRepository.FindByCondition(u => u.Email == dto.Email).FirstOrDefault();
           
            if (user == null)
                return await System.Threading.Tasks.Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status404NotFound, new { message = "User with email was not found." }));

            _mapper.Map(dto, user);

            // Only update password if provided
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            user.CreatedAt = DateTime.UtcNow;

            _auditLogService.LogAction(callerId, null, $"Updated User {user.UserId}");

            await _unitOfWork.SaveChangesAsync();

            return await System.Threading.Tasks.Task.FromResult<IActionResult>(Ok(new { message = "User Updated Successfully." }));
        }

        [HttpGet("deleteUser/{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var user = _unitOfWork.userRepository.GetById(id);
      
            if (user == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new { message = "User does not found." });
            }
            
            _unitOfWork.userRepository.Delete(user);

            _auditLogService.LogAction(callerId, null, $"Deleted User {user.UserId}");

            await _unitOfWork.SaveChangesAsync();

            return Ok();
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim("role", user.Role.Trim()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Trim())
        };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
