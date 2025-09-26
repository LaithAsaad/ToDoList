using Repository_Layer.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_Layer.UnitOfWork
{
    public interface IUnitOfWork: IDisposable
    {
        void SaveChanges();
        Task SaveChangesAsync();
        IUserRepository userRepository { get; }
        ITaskRepository taskRepository { get; }
        ICategoryRepository categoryRepository { get; }
        IAuditLogRepository auditLogRepository { get; }
    }
}
