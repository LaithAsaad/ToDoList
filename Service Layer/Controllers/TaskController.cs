using AutoMapper;
using Domain_Entities_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Repository_Layer.UnitOfWork;
using Service_Layer.Data_Transfer_Objects;
using Service_Layer.Extensions;
using Service_Layer.Services;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using Task = Domain_Entities_Layer.Models.Task;

namespace Service_Layer.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : BaseController
    {
        private readonly IAuditLogService _auditLogService;
        private readonly IMapper _mapper;

        public TaskController(IUnitOfWork unitOfWork, IAuditLogService auditLogService, IMapper mapper) : base(unitOfWork)
        {
            _auditLogService = auditLogService;
            _mapper = mapper;
        }


        [HttpGet("getTasks")]
        [AllowAnonymous]
        public IActionResult GetTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = _unitOfWork.taskRepository.GetAll().AsQueryable();

            if(query == null)
            {
                return NotFound();
            }

            var result = query.ToPagedResult(page, pageSize);

            return Ok(result);
        }
        
        [HttpGet("getTask/{id}")]
        [AllowAnonymous]
        public IActionResult GetTask(int id)
        {
            var task = _unitOfWork.taskRepository.GetById(id);
            if (task == null)
                return NotFound(new { message = "Task does not exist" });

            return Ok(task);
        }

        [HttpGet("deleteTask/{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var task = _unitOfWork.taskRepository.GetById(id);
            if (task == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new { message = "Task does not found." });
            }

            _unitOfWork.taskRepository.Delete(task);

            _auditLogService.LogAction(callerId, task.TaskId, "Deleted Task");

            await _unitOfWork.SaveChangesAsync();

            return Ok();
            
        }

        [HttpPost("update")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update([FromBody] UpdateTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var task = _unitOfWork.taskRepository.FindByCondition(u => u.Title == dto.Title).FirstOrDefault();
            if (task == null)
                return StatusCode(StatusCodes.Status404NotFound, new { message = "Task with name was not found." });

            _mapper.Map(dto, task);

            _auditLogService.LogAction(callerId, task.TaskId, "Updated Task");

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Task Updated Successfully." });
        }

        [HttpPost("create")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingTask = (_unitOfWork.taskRepository.FindByCondition(u => u.Title == dto.Title).FirstOrDefault());
            if (existingTask != null)
                return BadRequest("Task is already registered.");

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            // Map DTO -> Entity
            var task = _mapper.Map<Task>(dto);
            task.CreatedByUser = callerId;
            
            _unitOfWork.taskRepository.Add(task);

            _auditLogService.LogAction(callerId, task.TaskId, "Created Task");

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Task created Successfully." });
        }

        [HttpPost("complete")]
        [AllowAnonymous]
        public async Task<IActionResult> Complete([FromBody] CompleteTaskDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = _unitOfWork.taskRepository.FindByCondition(u => u.Title == dto.Title).FirstOrDefault();
            if (task == null)
                return StatusCode(StatusCodes.Status404NotFound, new { message = "Task with name was not found." });

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            _mapper.Map(dto, task);
            task.CompletedByUser = callerId;

            _auditLogService.LogAction(callerId, task.TaskId, "Completed Task");

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Task Status Updated Successfully." });
        }

        [HttpGet("filter")]
        [AllowAnonymous]
        public IActionResult FilterTasks([FromQuery] int? categoryId,
                                        [FromQuery] string? priority,
                                        [FromQuery] bool? status)
        {
            var query = _unitOfWork.taskRepository.GetAll().AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(t => t.Priority == priority);

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            var tasks = query.ToList();
            return Ok(tasks);
        }

    }
}
