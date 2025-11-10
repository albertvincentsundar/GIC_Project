using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService.API.Messaging;
using UserService.Domain;
using UserService.Infrastructure;
using UserCreatedEvent = UserService.API.Messaging.UserCreatedEvent;

namespace UserService.Application
{
    public class UserService : IUserService
    {
        private readonly UserDbContext _context;

        private readonly KafkaProducerService kafkaProducer;
        private readonly ILogger<UserService> _logger;
        public UserService(UserDbContext context, KafkaProducerService kafka, ILogger<UserService> logger)
        {
            _context = context;
            kafkaProducer = kafka;
            _logger = logger;
        }

        public IEnumerable<User> GetAll()
        {
            try
            {
                return _context.Users.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetAll),
                         ex.Message));

                return null;
            }
        }

        public User? GetById(Guid id)
        {
            try
            {
                return _context.Users.Find(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(GetById),
                         ex.Message));

                return null;
            }
        }

        public async Task<User> Create(User user)
        {
            try
            {
                _context.Users.Add(user);
                _context.SaveChanges();

                // Create and publish the event
                var userEvent = new UserCreatedEvent
                {
                    UserId = user.Id,
                    UserName = user.Username,
                    Email = user.Email
                };

                await kafkaProducer.PublishUserCreatedEventAsync(userEvent);
                return user;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}: {3} ",
                        DateTime.Now,
                        nameof(Create),
                        "Database update failed while saving user.",
                        dbEx.Message));
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Format("[{0:yyyy-MM-dd HH:mm:ss}] Error in {1}: {2}",
                         DateTime.Now,
                         nameof(Create),
                         ex.Message));

                return null;
            }
        }



    }
}