using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Service_Layer.Controllers;
using Service_Layer.Data_Transfer_Objects;
using Domain_Entities_Layer.Models;
using Service_Layer.Services;
using Repository_Layer.UnitOfWork;
using AutoMapper;
using Task = System.Threading.Tasks.Task;

namespace ToDoList.IntegrationTests
{
    public class UserControllerIntegrationTests
    {
        private readonly ToDoListContext _context;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IAuditLogService _auditLogService;

        private readonly UserController _controller;

        public UserControllerIntegrationTests()
        {
         
            var options = new DbContextOptionsBuilder<ToDoListContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            _context = new ToDoListContext(options);

           
            _context.Users.Add(new User
            {
                FirstName = "OwnerFirst",
                LastName = "OwnerLast",
                Email = "owner@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("owner123."),
                Role = "Owner",
                CreatedAt = DateTime.UtcNow
            });
            _context.SaveChanges();

            _unitOfWork = new UnitOfWork(_context);

           
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<Service_Layer.Mappings.MappingProfile>();
            });
            _mapper = mapperConfig.CreateMapper();

            
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Jwt:Key", "MyUltraSecretKeyThatNobodyKnows123!"},
                {"Jwt:Issuer", "ToDoListAPI"},
                {"Jwt:Audience", "ToDoListClients"}
            };
            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _auditLogService = new AuditLogService(_unitOfWork);

            _controller = new UserController(_unitOfWork, _config, _auditLogService, _mapper);
        }


        [Fact]
        public async Task SignIn_ShouldReturnOk_WhenValidCredentials()
        {
            // Arrange
            var dto = new LoginDto { Email = "owner@gmail.com", Password = "owner123." };

            // Act
            var result = await _controller.SignIn(dto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}
