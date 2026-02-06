using Mediator.In.Core.SearchSignatureForCustomerByNumber.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.LoadCategoryTypes.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string Index { get; set; }
        public string IdentificationCount { get; set; }
        public List<IdentificationDocInfoVO> IdentificationDocInfo { get; set; }


        public static ResultDataModel Create(IdentificationDocInfoResultVO responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                CustomerNumber = responseModel.CustomerNumber,
                Index = responseModel.Index,
                IdentificationCount = responseModel.IdentificationCount,
                IdentificationDocInfo = responseModel.IdentificationDocInfoVOList?.IdentificationDocInfoVO,
            };
        }
    }
}