using Domain_Entities_Layer.Models;
using Repository_Layer.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = Domain_Entities_Layer.Models.Task;

namespace Repository_Layer.Repositories
{
    public class TaskRepository : BaseRepository<Task>, ITaskRepository
    {
        public TaskRepository(ToDoListContext context) : base(context){}
    }
}
