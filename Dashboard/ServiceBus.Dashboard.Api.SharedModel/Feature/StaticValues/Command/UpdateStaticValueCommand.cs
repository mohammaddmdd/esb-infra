using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command
{
    public class UpdateStaticValueCommand : CreateStaticValueCommand
    {
        public Guid Guid { get; set; }
    }
}
