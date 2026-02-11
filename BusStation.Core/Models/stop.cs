using System;
using System.ComponentModel.DataAnnotations;

namespace BusStation.Core.Models
{
    public class Stop
    {
        [Key]
        public Guid StopId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}