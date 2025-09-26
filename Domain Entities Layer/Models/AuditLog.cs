using System;
using System.Collections.Generic;

namespace Domain_Entities_Layer.Models
{
    public partial class AuditLog
    {
        public int LogId { get; set; }
        public int UserId { get; set; }
        public int? TaskId { get; set; }
        public string Action { get; set; } = null!;
        public DateTime Date { get; set; }

        public virtual Task? Task { get; set; }
        public virtual User User { get; set; } = null!;
    }
}
