using System;

namespace Mediator.Cms.IssuePin.Models
{
    internal class ResultDataModel
    {
        public string CardNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string CardHolderFullName { get; set; }
        public string Pin1 { get; set; }
        public string Pin2 { get; set; }
        public string BranchCode { get; set; }
        public string RegisteredUserId { get; set; }
        public string TransactionDate { get; set; }

        public static ResultDataModel Create(SuccessResponseModel successResponseModel)
        {
            if (successResponseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CardNumber = successResponseModel.CardPAN,
                CustomerNumber = successResponseModel.CustomerNumber,
                CardHolderFullName = successResponseModel.CardHolderFullName,
                Pin1 = successResponseModel.Pin1,
                Pin2 = successResponseModel.Pin2,
                BranchCode = successResponseModel.BranchCode,
                RegisteredUserId = successResponseModel.AuthorityId,
                TransactionDate = successResponseModel.RequestDate + " " + DateTime.Now.TimeOfDay.ToString().Substring(0, 12)
            };
        }
    }
}
