using System.ComponentModel.DataAnnotations;

namespace SmartHomeApi.Models
{
    public class Sensor
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public double Value { get; set; }

        // Связь с устройством
        public int DeviceId { get; set; }
        public Device? Device { get; set; }
    }
}
