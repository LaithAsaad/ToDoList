using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository_Layer.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Controllers
{
    [Authorize(Roles = "Owner")] // Only owners should view logs
    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController : BaseController
    {
        public AuditLogController(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        [HttpGet("getAll")]
        public IActionResult GetAll()
        {
            var logs = _unitOfWork.auditLogRepository
                .GetAll()
                .OrderByDescending(l => l.Date)
                .ToList();

            return Ok(logs);
        }

        [HttpGet("byUser/{userId}")]
        public IActionResult GetByUser(int userId)
        {
            var logs = _unitOfWork.auditLogRepository
                .FindByCondition(l => l.UserId == userId)
                .OrderByDescending(l => l.Date)
                .ToList();

            return Ok(logs);
        }

        [HttpGet("byTask/{taskId}")]
        public IActionResult GetByTask(int taskId)
        {
            var logs = _unitOfWork.auditLogRepository
                .FindByCondition(l => l.TaskId == taskId)
                .OrderByDescending(l => l.Date)
                .ToList();

            return Ok(logs);
        }
    }
}
