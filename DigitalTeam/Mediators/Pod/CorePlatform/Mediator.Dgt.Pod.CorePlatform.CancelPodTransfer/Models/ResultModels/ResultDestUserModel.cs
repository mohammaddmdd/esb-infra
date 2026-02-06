using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultDestUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static ResultDestUser Create(ResponseDestUser data)
        {
            if (data == null)
                return null;

            return new ResultDestUser 
            {
                Id = data.Id,   
                Name = data.Name,   
                ProfileImage = data.ProfileImage,   
                SsoIssuerCode= data.SsoIssuerCode
            };
        }
    }
}
