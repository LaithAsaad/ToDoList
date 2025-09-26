using AutoMapper;
using Domain_Entities_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Repository_Layer.UnitOfWork;
using Service_Layer.Data_Transfer_Objects;
using Service_Layer.Extensions;
using Service_Layer.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : BaseController
    {
        private readonly IConfiguration _config; // to read JWT settings from appsettings.json
        private readonly IMapper _mapper;
        private readonly IAuditLogService _auditLogService;

        public CategoryController(IUnitOfWork unitOfWork, IConfiguration config, IMapper mapper, IAuditLogService auditLogService) : base(unitOfWork)
        {
            _config = config;
            _mapper = mapper;
            _auditLogService = auditLogService;
        }

        [HttpGet("getCategories")]
        [Authorize(Roles = "Owner")]
        public IActionResult GetCategories([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var query = _unitOfWork.categoryRepository.GetAll().AsQueryable();

            if (query == null)
            {
                return NotFound();
            }

            var result = query.ToPagedResult(page, pageSize);

            return Ok(result);
        }

        [HttpGet("getCategory/{id}")]
        [Authorize(Roles = "Owner")] 
        public IActionResult GetCategory(int id)
        {
            var category = _unitOfWork.categoryRepository.GetById(id);
            if (category == null)
                return NotFound(new { message = "Category does not exist" });

            return Ok(category);
        }

        [HttpGet("deleteCategory/{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var category = _unitOfWork.categoryRepository.GetById(id);
            if (category == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, new { message = "Category does not found." });
            }
            
            _unitOfWork.categoryRepository.Delete(category);

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            _auditLogService.LogAction(callerId, null, $"Deleted Category {category.CategoryId}");

            await _unitOfWork.SaveChangesAsync();

            return Ok();
            
        }

        [HttpPost("update")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Update([FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = _unitOfWork.categoryRepository.FindByCondition(u => u.Name == dto.Name).FirstOrDefault();
            if (category == null)
                return StatusCode(StatusCodes.Status404NotFound, new { message = "Category with name was not found." });

            category = _mapper.Map<Category>(dto);

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            _auditLogService.LogAction(callerId, null, $"Updated Category {category.CategoryId}");

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Category Updated Successfully." });
        }

        [HttpPost("create")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Create([FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingCategory = (_unitOfWork.categoryRepository.FindByCondition(u => u.Name == dto.Name).FirstOrDefault());
            if (existingCategory != null)
                return BadRequest("Category is already registered.");

            var category = _mapper.Map<Category>(dto);

            _unitOfWork.categoryRepository.Add(category);

            var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            _auditLogService.LogAction(callerId, null, $"Created Category {category.CategoryId}");

            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Category created Successfully." });
        }
    }
}
