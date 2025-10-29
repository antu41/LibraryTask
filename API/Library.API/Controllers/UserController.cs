using API.DTOs;
using Bogus;
using Library.API.Data;
using Library.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IMemoryCache _cache;
        private const string UsersCacheKey = "users_all";

        public UsersController(AppDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto dto)
        {
            var u = new User
            {
                Id = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Age = dto.Age,
                Email = dto.Email,
                TimeStamp = DateTime.UtcNow
            };
            _db.Users.Add(u);
            await _db.SaveChangesAsync();
            _cache.Remove(UsersCacheKey); // invalidate cache
            return CreatedAtAction(nameof(GetUser), new { id = u.Id }, u);
        }

        [HttpPost("create-bulk-users")]
        public async Task<IActionResult> CreateBulkUsers()
        {
            // generate 10k users with Bogus
            var faker = new Faker<User>()
                .RuleFor(u => u.Id, f => Guid.NewGuid().ToString())
                .RuleFor(u => u.Name, f => f.Name.FullName())
                .RuleFor(u => u.Age, f => f.Random.Int(18, 70))
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.Name))
                .RuleFor(u => u.TimeStamp, f => DateTime.UtcNow);

            var users = new List<User>(10000);
            for (int i = 0; i < 10000; i++)
                users.Add(faker.Generate());

            await _db.Users.AddRangeAsync(users);
            await _db.SaveChangesAsync();
            _cache.Remove(UsersCacheKey);
            return Ok(new { inserted = users.Count });
        }

        [HttpGet("fetch-users")]
        public async Task<IActionResult> FetchUsers()
        {
            if (!_cache.TryGetValue(UsersCacheKey, out List<User> cached))
            {
                var users = await _db.Users.AsNoTracking().ToListAsync();
                // cache for 5 minutes
                _cache.Set(UsersCacheKey, users, TimeSpan.FromMinutes(5));
                return Ok(users);
            }
            return Ok(cached);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            return Ok(u);
        }
    }
}