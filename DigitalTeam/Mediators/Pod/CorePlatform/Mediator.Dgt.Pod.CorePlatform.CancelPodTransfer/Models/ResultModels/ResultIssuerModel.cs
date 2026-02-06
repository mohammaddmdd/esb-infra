using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultIssuer
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public string SsoIssuerCode { get; set; }

        public static ResultIssuer Create(ResponseIssuer data)
        {
            if (data == null)
                return null;

            return new ResultIssuer
            {
                Id = data.Id,   
                Name = data.Name,       
                SsoId = data.SsoId, 
                SsoIssuerCode = data.SsoIssuerCode, 
            };
        }

    }
}
