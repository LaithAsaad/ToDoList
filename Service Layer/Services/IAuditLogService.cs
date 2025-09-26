using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Services
{
    public interface IAuditLogService
    {
        void LogAction(int userId, int? taskId, string action);
    }
}
