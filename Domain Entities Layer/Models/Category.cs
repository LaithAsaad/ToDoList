using System;
using System.Collections.Generic;

namespace Domain_Entities_Layer.Models
{
    public partial class Category
    {
        public Category()
        {
            Tasks = new HashSet<Task>();
        }

        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public virtual ICollection<Task> Tasks { get; set; }
    }
}
