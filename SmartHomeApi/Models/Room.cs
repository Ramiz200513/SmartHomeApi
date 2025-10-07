using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartHomeApi.Models
{
    public class Room
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "";

        // Связь с домом
        public int HomeId { get; set; }
        public Home? Home { get; set; }

        // Список устройств
        public ICollection<Device>? Devices { get; set; }
    }
}
