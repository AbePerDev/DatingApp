using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase
    {
        [HttpGet]
        public async Task<IReadOnlyList<AppUser>> GetMembers()
        {
            var members =await context.Users.ToListAsync();
            return members;
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetMember(string id)
        {
            var member =await context.Users.FindAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }
    }
}
