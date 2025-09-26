using Domain_Entities_Layer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = Domain_Entities_Layer.Models.Task;

namespace Repository_Layer.IRepositories
{
    public interface ITaskRepository : IBaseRepository<Task>{}
}
