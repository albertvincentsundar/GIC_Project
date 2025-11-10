using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserServiceTests
{
    public interface IKafkaProducer
    {
        void Publish(string topic, string message);
    }

}
