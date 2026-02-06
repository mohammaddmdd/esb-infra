using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.CCA.ScoringApiServices.Models
{
    public class ResultDataModel
    {
        public List<ValidApiservice> ValidApiServices { get; set; }
        public List<InprogressApiServices> InprogressApiServices { get; set; }
        public List<InCallingListApiServices> InCallingListApiServices { get; set; }
        public List<OtherApiServices> ApiService { get; set; }
        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null)
            {
                return new ResultDataModel
                {
                    ValidApiServices = response.ValidApiServices?.Select(x => new ValidApiservice
                    {
                       ApiServiceBusinessId = x?.ApiServiceBusinessId,
                       ApiServiceTitle = x?.ApiServiceTitle,
                       ExpireTime = x?.ExpireTime,
                    }).ToList(),
                    InprogressApiServices = response.InprogressApiServices?.Select(x => new InprogressApiServices
                    {
                        ApiServiceBusinessId= x?.ApiServiceBusinessId,
                        ApiServiceTitle= x?.ApiServiceTitle
                    }).ToList(),
                    InCallingListApiServices = response.InCallingListApiServices?.Select(x => new InCallingListApiServices
                    {
                        ApiServiceBusinessId = x?.ApiServiceBusinessId,
                        ApiServiceTitle = x?.ApiServiceTitle
                    }).ToList(),
                    ApiService = response.OtherApiServices?.Select(x=>new OtherApiServices
                    {
                        ApiServiceBusinessId = x?.ApiServiceBusinessId,
                        ApiServiceTitle = x?.ApiServiceTitle
                    }).ToList()
                };
            }
            else return null;
        }
    }
}
