using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomeApi.Data;
using SmartHomeApi.Models;

namespace SmartHomeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly SmartHomeContext _context;

        public DevicesController(SmartHomeContext context)
        {
            _context = context;
        }

        // ✅ Получение всех устройств
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
        {
            return await _context.Devices
                .Include(d => d.Sensors)
                .ToListAsync();
        }

        // ✅ Добавление нового устройства в конкретный дом (по RoomId)
        [HttpPost("{homeId}")]
        public async Task<ActionResult<Device>> AddDevice(int homeId, [FromBody] Device device)
        {
            // Находим комнату, связанную с домом
            var room = await _context.Rooms.FirstOrDefaultAsync(r => r.HomeId == homeId);

            if (room == null)
            {
                return BadRequest($"Room for HomeId={homeId} not found.");
            }

            device.RoomId = room.Id;
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDevices), new { id = device.Id }, device);
        }
    }
}
