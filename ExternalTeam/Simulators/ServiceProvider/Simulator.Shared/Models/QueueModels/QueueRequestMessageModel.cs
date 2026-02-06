using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.QueueModels
{
    public class QueueRequestMessageModel
    {
        public object Body { get; set; }
        public string Route { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Method { get; set; }
        public string CoRelationId { get; set; }

    }
}
