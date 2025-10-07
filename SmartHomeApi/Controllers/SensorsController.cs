using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomeApi.Data;
using SmartHomeApi.Models;

namespace SmartHomeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorsController : ControllerBase
    {
        private readonly SmartHomeContext _context;

        public SensorsController(SmartHomeContext context)
        {
            _context = context;
        }

        // ✅ Получение всех сенсоров
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sensor>>> GetSensors()
        {
            return await _context.Sensors
                .Include(s => s.Device)
                .ToListAsync();
        }

        // ✅ Получение сенсора по Id
        [HttpGet("{id}")]
        public async Task<ActionResult<Sensor>> GetSensor(int id)
        {
            var sensor = await _context.Sensors
                .Include(s => s.Device)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sensor == null)
                return NotFound();

            return sensor;
        }

        // ✅ Добавление нового сенсора к устройству
        [HttpPost("{deviceId}")]
        public async Task<ActionResult<Sensor>> AddSensor(int deviceId, [FromBody] Sensor sensor)
        {
            var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == deviceId);
            if (device == null)
                return BadRequest($"Device with Id={deviceId} not found.");

            sensor.DeviceId = deviceId;
            _context.Sensors.Add(sensor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSensor), new { id = sensor.Id }, sensor);
        }

        // ✅ Обновление значения сенсора
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSensorValue(int id, [FromBody] double value)
        {
            var sensor = await _context.Sensors.FindAsync(id);
            if (sensor == null)
                return NotFound();

            sensor.Value = value;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
