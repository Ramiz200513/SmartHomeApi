using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SmartHomeApi.Models
{
    public class Home
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public double Temperature { get; set; } // новое поле
        public int UserId { get; set; }
        public User? User { get; set; }
        public ICollection<Room>? Rooms { get; set; }
    }

}
