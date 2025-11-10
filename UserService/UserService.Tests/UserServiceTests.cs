using Castle.Core.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using UserService.API.Messaging;
using UserService.Domain;
using UserService.Infrastructure;
using Xunit;
using static System.Net.WebRequestMethods;
using UserCreatedEvent = UserService.API.Messaging.UserCreatedEvent;
using UserMicroService = UserService.Application.UserService;
using Microsoft.Extensions.Logging;

namespace UserServiceTests
{
    public class UserServiceTests
    {
     
        private UserDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<UserDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new UserDbContext(options);
        }


        [Fact]
        public async Task CreateUser_ShouldAddUserToInMemory()
        {
            var context = GetDbContext();           

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();

            var mockLogger = new Mock<ILogger<UserMicroService>>();          
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var service = new UserMicroService(context, mockProducer.Object, mockLogger.Object);

            var user = new User { Username = "Sundar Albert", Email = "test123@yahoo.com" };
            var result =  await service.Create(user);            

            Assert.NotNull(result);
            Assert.Equal("Sundar Albert", result.Username);
            //Assert.Single(await context.Users.ToListAsync());
            
            

            mockProducer.Verify(p => p.PublishUserCreatedEventAsync(mockUserEvent.Object), Times.Once);
        }

        [Fact]
        public async Task GetUserByIdAsync_ShouldReturnCorrectUser()
        {
            var context = GetDbContext();

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var mockLogger = new Mock<ILogger<UserMicroService>>();
            var service = new UserMicroService(context, mockProducer.Object, mockLogger.Object);

            var user = new User { Username = "bob", Email = "bob@example.com" };
            var result = await service.Create(user);

            var fetched =  service.GetById(result.Id);

            Assert.NotNull(fetched);
            Assert.Equal("bob", fetched.Username);
        }

        [Fact]
        public async Task GetAllUsersAsync_ShouldReturnAllUsers()
        {
            var context = GetDbContext();

            var mockConfig = new Mock<IConfiguration>();
            var mockUserEvent = new Mock<UserCreatedEvent>();
            var mockProducer = new Mock<KafkaProducerService>(mockConfig.Object);
            var mockLogger = new Mock<ILogger<UserMicroService>>();
            var service = new UserMicroService(context, mockProducer.Object, mockLogger.Object);            

            var result1 = await service.Create(new User { Username = "user1", Email = "u1@example.com" });
            var result2 = await service.Create(new User { Username = "user2", Email = "u2@example.com" });

            var users =  service.GetAll();
            
            Assert.Equal(2, users.Count());
            Assert.Contains(users, u => u.Username == "user1");
            Assert.Contains(users, u => u.Username == "user2");
        }


    }
}