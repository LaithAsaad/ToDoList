using System;
using System.Collections.Generic;

namespace Domain_Entities_Layer.Models
{
    public partial class User
    {
        public User()
        {
            AuditLogs = new HashSet<AuditLog>();
            TaskCompletedByUserNavigations = new HashSet<Task>();
            TaskCreatedByUserNavigations = new HashSet<Task>();
        }

        public int UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<AuditLog> AuditLogs { get; set; }
        public virtual ICollection<Task> TaskCompletedByUserNavigations { get; set; }
        public virtual ICollection<Task> TaskCreatedByUserNavigations { get; set; }
    }
}
