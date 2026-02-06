using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetLifeInsuranceConditionCode.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null ||
                responseModel.LifeInsuranceConditionCodeReturnVO == null || !responseModel.LifeInsuranceConditionCodeReturnVO.Any())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.LifeInsuranceConditionCodeReturnVO.Select(item => new ResultData
                {
                    BranchGroupName = item.BranchGroupName,
                    LifeInsuranceConditionCode = item.LifeInsuranceConditionCode,
                    LoanType = item.LoanTypeVOList?.LoanTypeVO,
                    RespiteType = item.RespiteTypeVOList?.RespiteTypeVO
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        public string BranchGroupName { get; set; }
        public string LifeInsuranceConditionCode { get; set; }
        public List<LoanTypeVO> LoanType { get; set; }
        public List<RespiteTypeVO> RespiteType { get; set; }
    }
}