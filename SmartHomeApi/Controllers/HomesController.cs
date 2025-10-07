using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomeApi.Data;
using SmartHomeApi.Models;

namespace SmartHomeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomesController : ControllerBase
    {
        private readonly SmartHomeContext _context;

        public HomesController(SmartHomeContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Home>>> GetHomes()
        {
            return await _context.Homes
                .Include(h => h.Rooms)
                .ThenInclude(r => r.Devices)
                .ThenInclude(d => d.Sensors)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Home>> CreateHome(Home home)
        {
            _context.Homes.Add(home);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHomes), new { id = home.Id }, home);
        }
    }
}
