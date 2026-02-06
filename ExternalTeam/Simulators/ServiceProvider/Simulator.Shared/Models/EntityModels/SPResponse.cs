using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.EntityModels
{
    public class SPResponse : ObjectModel
    {
        public string KeyCell { get; set; }
        public string KeyValue { get; set; }
        public Template Template { get; set; }
        public long TemplateId { get; set; }
    }
}
