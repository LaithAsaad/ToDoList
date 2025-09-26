using Domain_Entities_Layer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repository_Layer.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Layer.Controllers
{
    public class SearchController : BaseController
    {
        public SearchController(IUnitOfWork unitOfWork):base(unitOfWork) { }

        [HttpGet("search")]
        [Authorize]
        public IActionResult Search(string entity,string? text,int? categoryId,string? priority)
        {
            if (User.IsInRole("Owner"))
            {
                // Owner can search anywhere
                return entity.ToLower() switch
                {
                    "tasks" => SearchTasks(text, categoryId, priority),
                    "users" => SearchUsers(text),
                    "categories" => SearchCategories(text),
                    _ => BadRequest("Unknown entity")
                };
            }
            else if (User.IsInRole("Guest"))
            {
                // Guest can search only tasks and categories
                return entity.ToLower() switch
                {
                    "tasks" => SearchTasks(text, categoryId, priority),
                    "categories" => SearchCategories(text),
                    _ => Forbid()
                };
            }

            return Forbid();
        }

        private IActionResult SearchTasks(string? text, int? categoryId, string? priority)
        {
            var query = _unitOfWork.taskRepository.GetAll().AsQueryable();
            if (!string.IsNullOrWhiteSpace(text))
                query = query.Where(t => t.Title.Contains(text) || t.Description.Contains(text));
            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);
            if (!string.IsNullOrWhiteSpace(priority))
                query = query.Where(t => t.Priority == priority);

            return Ok(query.ToList());
        }

        private IActionResult SearchUsers(string? text)
        {
            var query = _unitOfWork.userRepository.GetAll().AsQueryable();
            if (!string.IsNullOrWhiteSpace(text))
                query = query.Where(u =>
                    u.FirstName.Contains(text) ||
                    u.LastName.Contains(text) ||
                    u.Email.Contains(text));

            return Ok(query.ToList());
        }

        private IActionResult SearchCategories(string? text)
        {
            var query = _unitOfWork.categoryRepository.GetAll().AsQueryable();
            if (!string.IsNullOrWhiteSpace(text))
                query = query.Where(c => c.Name.Contains(text));

            return Ok(query.ToList());
        }
    }
}
