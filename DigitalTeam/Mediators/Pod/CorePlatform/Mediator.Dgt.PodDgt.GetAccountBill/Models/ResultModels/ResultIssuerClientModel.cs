using Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResultModels
{
    public class ResultIssuerClient
    {

        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }


        public static ResultIssuerClient Create(ResponseIssuerClient data)
        {
            if (data == null)
                return null;

            return new ResultIssuerClient
            {
               Id = data.Id,
               Name = data.Name,
               SsoId = data.SsoId,
               SsoIssuerCode = data.SsoIssuerCode

            };
        }


    }
}
