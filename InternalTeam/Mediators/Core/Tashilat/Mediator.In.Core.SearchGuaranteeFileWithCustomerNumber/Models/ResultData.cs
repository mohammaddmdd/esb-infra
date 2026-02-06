using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchGuaranteeFileWithCustomerNumber.Models
{
    public class ResultData
    {
        public List<ResultDataModel> Result { get; set; }

        public static ResultData Create(ResponseModel responseModel)
        {
            return new ResultData
            {
                Result = ResultDataModel.Create(responseModel)
            };
        }
    }

    public class ResultDataModel
    {
        public string GuaranteeFileCode { get; set; }
        public string GuaranteeFileAmount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string GuaranteePracticalType { get; set; }
        public string IssueDate { get; set; }
        public string ExpireDate { get; set; }

        public static List<ResultDataModel> Create(ResponseModel responseModel)
        {
            return responseModel?.GuaranteeFileDataVOList?.GuaranteeFileDataVo?.Select(item => new ResultDataModel
            {
                GuaranteeFileCode = item.GuaranteeFileCode,
                GuaranteeFileAmount = item.GuaranteeFileAmount,
                Currency = item.Currency,
                Status = item.Status,
                GuaranteePracticalType = item.GuaranteePracticalType,
                IssueDate = item.IssueDate,
                ExpireDate = item.ExpireDate
            }).ToList();
        }
    }
}
