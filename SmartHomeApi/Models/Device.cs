using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartHomeApi.Models
{
    public class Device
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public bool IsOn { get; set; } = false;

        // Связь с комнатой
        public int RoomId { get; set; }
        public Room? Room { get; set; }

        // Список сенсоров
        public ICollection<Sensor>? Sensors { get; set; }
    }
}
