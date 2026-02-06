using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetUserCeilingAmount.Models
{
    public class ResultDataModel
    {
        public List<MaxAmountService> Result { get; set; }
        

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null 
                || responseModel.ServiceVOList == null 
                || responseModel.ServiceVOList?.MaxAmountServiceVO == null 
                || !responseModel.ServiceVOList.MaxAmountServiceVO.Any())
                return null;

            return new ResultDataModel
            {
                Result = responseModel.ServiceVOList.MaxAmountServiceVO.Select(x => new MaxAmountService()
                {

                    PersonnelCode = x.PersonnelCode,
                    BranchCode = x.BranchCode,
                    MaxAmount = x.MaxAmount,
                }).ToList()
            };
        }
    }
    public class MaxAmountService
    {
        public string PersonnelCode { get; set; }
        public string BranchCode { get; set; }
        public string MaxAmount { get; set; }
    }
}
