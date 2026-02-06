using System.Collections.Generic;

namespace Mediator.In.Cms.CustomerLoanAccNumberListInquiry.Models
{
    public class ResultDataModel
    {
        public List<string> LoanAccNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                LoanAccNumber = responseModel.LoanAccNumber,
            };
        }
    }
}
