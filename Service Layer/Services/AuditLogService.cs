using Domain_Entities_Layer.Models;
using Repository_Layer.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuditLogService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void LogAction(int userId, int? taskId, string action)
        {
            var log = new AuditLog
            {
                UserId = userId,
                TaskId = taskId,
                Action = action,
                Date = DateTime.UtcNow
            };

            _unitOfWork.auditLogRepository.Add(log);
        }
    }
}
