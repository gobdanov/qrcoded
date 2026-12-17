using System;

namespace common.Models
{
    public class Log
    {
        public int Id { get; set; }
        public Nullable<int> UserId { get; set; } = null;
        public string CabinetId { get; set; } = null;
        public string Action { get; set; }
        public string Description { get; set; } = null;
        public DateTime DateOfAction { get; set; }
    }
}
