using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    /// <summary>
    ///  ValuePlace =>>
    ////    RequestBody,
    ////    RequestQueryString,
    ////    RequestHeader,
    ////    ResponseBody,
    ////    ResponseHeader,
    ////    RedisService,
    ////    Redis,
    ////    AppSettings,
    ////    InternalOperations
    /// </summary>
    public class ModuleApiStepPropMapping : Entity
    {
        public ModuleApiStepPropMapping()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public string ValuePlace { get; set; }
        public string PropName { get; set; }
        public string PropValuePaths { get; set; }
        public string ContentType { get; set; }
        public ModuleApiStep ModuleApiStep { get; set; }
    }

}
