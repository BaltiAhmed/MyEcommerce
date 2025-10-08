using Core.DTOs;
using Core.Models;
using Microsoft.AspNetCore.Mvc;
using UserService.Interfaces;
using UserService.Services;

namespace UserService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserRepository _repository;
        private readonly JwtService _jwt;
        private readonly KafkaProducerService _kafka;

        public AccountController(IUserRepository repository, JwtService jwt, KafkaProducerService kafka)
        {
            _repository = repository;
            _jwt = jwt;
            _kafka = kafka;
        }

        [HttpPost("/account")]
        public async Task<IActionResult> Register(UserDto dto)
        {
            var existing = await _repository.GetByEmailAsync(dto.Email);
            if (existing != null)
                return BadRequest("User already exists.");

            var user = new User
            {
                Username = dto.Username,
                Firstname = dto.Firstname,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _repository.AddAsync(user);

            await _kafka.PublishAsync(new { Event = "UserRegistered", UserId = user.Id, user.Email });

            return Ok("Account created successfully.");
        }

        [HttpPost("/token")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _repository.GetByEmailAsync(dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            var token = _jwt.GenerateToken(user);
            return Ok(new { Token = token });
        }
    }
}
