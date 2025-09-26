using System;
using System.Collections.Generic;

namespace Domain_Entities_Layer.Models
{
    public partial class Task
    {
        public Task()
        {
            AuditLogs = new HashSet<AuditLog>();
        }

        public int TaskId { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool Status { get; set; }
        public string Priority { get; set; } = null!;
        public int CategoryId { get; set; }
        public int CreatedByUser { get; set; }
        public int? CompletedByUser { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        public virtual Category Category { get; set; } = null!;
        public virtual User? CompletedByUserNavigation { get; set; }
        public virtual User CreatedByUserNavigation { get; set; } = null!;
        public virtual ICollection<AuditLog> AuditLogs { get; set; }
    }
}
