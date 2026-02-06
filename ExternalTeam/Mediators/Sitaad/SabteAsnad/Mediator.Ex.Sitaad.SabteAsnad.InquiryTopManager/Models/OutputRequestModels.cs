using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models
{
    public class OutputRequest
    {
        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("PassWord")]
        public string Password { get; set; }

        [JsonProperty("TheCCompany")]
        public TheCompanyOutputReq TheCCompany { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            
            return new OutputRequest
            {
                Username = username,
                Password = password,
                TheCCompany = TheCompanyOutputReq.Create(inputRequest)
            };
        }
    }

    public class TheCompanyOutputReq
    {
        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("THECCOMPANYPERSONLIST")]
        public List<CompanyPersonOutputReq> TheCompanyPersonList { get; set; }

        public static TheCompanyOutputReq Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new TheCompanyOutputReq
            {
                NationalCode = inputRequest.NationalCode,
                TheCompanyPersonList = inputRequest.TheCompanyPersonList.AnyNotNull() ? inputRequest.TheCompanyPersonList.Select(CompanyPersonOutputReq.Set).ToList() : null,
            };
        }
    }

    public class CompanyPersonOutputReq
    {
        [JsonProperty("NATIONALITYCODE")]
        public string NationalCode { get; set; }

        public static CompanyPersonOutputReq Set(CompanyPersonInputReq companyPerson)
        {
            if (companyPerson is null)
                return null;

            return new CompanyPersonOutputReq
            {
                NationalCode = companyPerson.NationalityCode,
            };
        }
    }
}
