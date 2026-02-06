using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.In.Core.CheckingStatusIbanBlocking.Model
{
    public class ResultDataModel
    {
        public bool IsBlocked { get; set; }

        public static ResultDataModel Create(IsDepositBlockedDTO responseModel)
        {

            if (responseModel == null || responseModel.IsBlocked == null)
                return null;

            return new ResultDataModel
            {
                IsBlocked = responseModel.IsBlocked.ToSafeBool()
            };
        }
    }
}
