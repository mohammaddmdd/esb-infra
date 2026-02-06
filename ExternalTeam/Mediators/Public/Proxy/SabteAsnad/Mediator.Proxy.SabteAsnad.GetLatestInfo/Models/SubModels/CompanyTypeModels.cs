using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class CompanyTypeResponse
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string Title { get; set; }
    }

    public class CompanyTypeResult
    {
        public string Code { get; set; }

        public string State { get; set; }

        public string Title { get; set; }

        public static CompanyTypeResult Create(CompanyTypeResponse companyType)
        {
            if (companyType is null)
                return null;
            return new CompanyTypeResult
            {
                Code = companyType.Code,
                State = companyType.State != null ? companyType.State.ToString() : null,
                Title = companyType.Title,
            };
        }
    }
}
