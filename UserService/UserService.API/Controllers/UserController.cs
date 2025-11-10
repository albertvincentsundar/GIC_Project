using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserService.Domain;
using UserService.Infrastructure;
using Microsoft.Extensions.Logging;

namespace UserService.API.Controllers
{    
    [Route("api/[controller]")] // Route: api/User
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;
        private readonly UserDbContext _context;

        public UserController(UserDbContext context, ILogger<UserController> logger)
        {
            _context = context;
            _logger = logger;
        }


        /// <summary>
        /// Create User
        /// </summary>
        /// <returns>Created user object with Guid assigned to UserId</returns>
        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                user.Id = Guid.NewGuid();
                _context.Users.Add(user);
                _context.SaveChanges();
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] {1} Error in {2}: {3}",
                         DateTime.Now,
                         nameof(CreateUser),
                         "Error in creating new user:",
                         ex.Message));
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// List all users 
        /// </summary>
        /// <returns>Returns all user details</returns>
        [HttpGet]
        public IEnumerable<User> GetAll() => _context.Users.ToList();


        /// <summary>
        /// Query User Data by userId by passing GUID as userId
        /// </summary>
        /// <returns>Returns user object</returns>
        [HttpGet("{id}")]
        public IActionResult GetUser(Guid id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return Ok(user);
        }


    }
}
