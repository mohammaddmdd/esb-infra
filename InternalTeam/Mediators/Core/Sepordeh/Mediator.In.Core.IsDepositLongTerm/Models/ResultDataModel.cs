using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.IsDepositLongTerm.Models
{
    public class ResultDataModel
    {
        public bool IsDepositLongTerm { get; set; }

        public static ResultDataModel Create(DepositLongTermDTO responseModel)
        {

            if (responseModel == null || responseModel.IsDepositLongTerm == null)
                return null;

            return new ResultDataModel
            {
                IsDepositLongTerm = responseModel.IsDepositLongTerm.ToSafeBool()
            };
        }
    }
}

