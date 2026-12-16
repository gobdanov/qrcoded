using System;

namespace common.Models
{
    public class Log
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string CabinetId { get; set; }
        public string Action { get; set; }
        public string Description { get; set; } = null;
        public DateTime DateOfAction { get; set; }
    }
}
