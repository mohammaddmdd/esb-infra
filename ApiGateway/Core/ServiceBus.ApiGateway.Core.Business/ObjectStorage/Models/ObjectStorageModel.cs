using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models
{
    public class ObjectStorageModel
    {
    }

    public class DownloadDllsCommandLogin
    {
        public string Version { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public string Password { get; set; }
    }
}
