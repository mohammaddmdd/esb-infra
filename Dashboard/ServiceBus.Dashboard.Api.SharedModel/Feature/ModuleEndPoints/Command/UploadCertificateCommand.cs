using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleEndPoints.Command
{
    public class UploadCertificateCommand
    {
        public IFormFile certificate { get; set; }
    }
}
