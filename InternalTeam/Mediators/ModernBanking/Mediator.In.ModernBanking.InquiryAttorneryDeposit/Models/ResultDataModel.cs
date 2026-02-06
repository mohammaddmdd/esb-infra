using System;

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models
{
    public interface IResponseBody { }
    public class ResultDataModel : IResponseBody
    {
        public bool Exists { get; set; }

        public static ResultDataModel Create(SuccessResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel()
            {
                Exists = responseModel.exists
            };
        }
    }
}


