using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiStepDecision : Entity
    {
        public ModuleApiStepDecision()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public int Index { get; set; }
        public string Kind { get; set; }
        public string Parameter { get; set; }
        public string ParamType { get; set; }
        public string Condition { get; set; }
        public string Value { get; set; }
        public int? GotoIndex { get; set; }
        public string Response { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public string ContentType { get; set; }
        public ModuleApiStep ModuleApiStep { get; set; }
        public bool MergeContent { get; set; }
    }
}
