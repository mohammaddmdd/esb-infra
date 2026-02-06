using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.SSO.SentCustomerVerificationOtp.Models
{
    public class ResultDataModel
    {
        public string MobileNumber { get; set; }

        public string CreateTimeOtp { get; set; }

        public string ExpireTimeOtp { get; set; }


        public static ResultDataModel Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                MobileNumber = response.MobileNumber,
                CreateTimeOtp = response.Iat,
                ExpireTimeOtp = response.Ttl
            };
        }
    }
}
