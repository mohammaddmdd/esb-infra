using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetCoveredBranch.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.BranchesInfoServiceVOList == null ||
                response.BranchesInfoServiceVOList.BranchesInfoServiceVO == null || 
                !response.BranchesInfoServiceVOList.BranchesInfoServiceVO.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.BranchesInfoServiceVOList.BranchesInfoServiceVO.Select(x => new ResultData
                {
                    BranchName = x.BranchName,
                    Address = x.Address,
                    BranchCode = x.BranchCode,
                    PhoneNumber = x.PhoneNumber,
                    PostalCode = x.PostalCode,
                    SamCode = x.SamCode,
                    SwiftCode = x.SwiftCode
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string PostalCode { get; set; }
        public string SamCode { get; set; }
        public string SwiftCode { get; set; }
    }


}
