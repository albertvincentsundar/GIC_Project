using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserService.Domain
{
    public class UserCreatedEvent
    {
        public int UserId { get; set; }
        public string Name { get; set; }
    }
}
