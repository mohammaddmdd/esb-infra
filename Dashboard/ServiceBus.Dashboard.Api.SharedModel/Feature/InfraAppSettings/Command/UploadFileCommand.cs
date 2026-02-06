using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Command
{
    public class UploadFileCommand
    {
        public IFormFile file { get; set; }
    }
}
