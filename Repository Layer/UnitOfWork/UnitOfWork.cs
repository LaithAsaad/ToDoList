using Domain_Entities_Layer.Models;
using Microsoft.EntityFrameworkCore;
using Repository_Layer.IRepositories;
using Repository_Layer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository_Layer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ToDoListContext _context;
        public IUserRepository userRepository { get; }
        public ITaskRepository taskRepository { get; }
        public ICategoryRepository categoryRepository { get; }
        public IAuditLogRepository auditLogRepository { get; }


        public UnitOfWork(ToDoListContext context)
        {
            _context = context;
            userRepository = new UserRepository(context);
            taskRepository = new TaskRepository(context);
            categoryRepository = new CategoryRepository(context);
            auditLogRepository = new AuditLogRepository(context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async System.Threading.Tasks.Task SaveChangesAsync() => await _context.SaveChangesAsync();

    }
}
