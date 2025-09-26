using Xunit;
using Moq;
using Service_Layer.Controllers;
using Repository_Layer.UnitOfWork;
using Microsoft.Extensions.Configuration;
using Service_Layer.Services;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Domain_Entities_Layer.Models;
using Service_Layer.Data_Transfer_Objects;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ToDoList.UnitTests
{
    public class UserControllerTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IAuditLogService> _mockAuditLogService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly IConfiguration _config;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockAuditLogService = new Mock<IAuditLogService>();
            _mockMapper = new Mock<IMapper>();

            var inMemorySettings = new Dictionary<string, string>
        {
            {"Jwt:Key", "testkey123456789testkey123456789"},
            {"Jwt:Issuer", "testIssuer"},
            {"Jwt:Audience", "testAudience"}
        };
            _config = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _controller = new UserController(_mockUnitOfWork.Object, _config, _mockAuditLogService.Object, _mockMapper.Object);
        }

        [Fact]
        public async System.Threading.Tasks.Task SignIn_ReturnsUnauthorized_WhenInvalidCredentials()
        {
            // Arrange
            var dto = new LoginDto { Email = "wrong@example.com", Password = "badpass" };
            _mockUnitOfWork.Setup(u => u.userRepository.FindByCondition(It.IsAny<System.Linq.Expressions.Expression<System.Func<User, bool>>>()))
                .Returns(new List<User>().AsQueryable()); // no user found

            // Act
            var result = await _controller.SignIn(dto);

            // Assert
            var unauthorized = Assert.IsType<ObjectResult>(result);
            Assert.Equal(401, unauthorized.StatusCode);
        }

        [Fact]
        public void GetUser_ReturnsOk_WhenUserExists()
        {
            // Arrange
            var user = new User { UserId = 1, Email = "test@example.com" };
            _mockUnitOfWork.Setup(u => u.userRepository.GetById(1)).Returns(user);

            // Act
            var result = _controller.GetUser(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedUser = Assert.IsType<User>(okResult.Value);
            Assert.Equal(user.UserId, returnedUser.UserId);
        }
    }
}