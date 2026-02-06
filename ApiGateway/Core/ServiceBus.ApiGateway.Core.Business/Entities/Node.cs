using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Node
    {
        public Node()
        {
            AMQueueNodes = new List<AMQueueNode>();
        }
        public int Id { get; set; }
        public string Ip { get; set; }
        public string MachineName { get; set; }

        public virtual List<AMQueueNode> AMQueueNodes { get; set; }

    }
}
