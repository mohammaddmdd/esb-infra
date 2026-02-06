using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{

    /// <summary>
    /// MappingArea =>>
    //      ResponseBody,
    //      BodyByte,
    //      UrlencodedParamString,
    //      UrlEncodedParam,
    //      QueueRequest,
    //      DbRequest,
    /// </summary>
    public class ModuleApiStepDataMapping : Entity
    {
        public ModuleApiStepDataMapping()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string MappingArea { get; set; }
        public string ContentType { get; set; }
        public string Headers { get; set; }
        public string Content { get; set; }
        public string ContentArray { get; set; }
        public HttpStatusCode? HttpStatusCode { get; set; }
        public ModuleApiStep ModuleApiStep { get; set; }
        public Guid ModuleApiStepId { get; set; }
        public bool MergeContent { get; set; }
    }
}
