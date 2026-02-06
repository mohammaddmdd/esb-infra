using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.FullBlockDeposit.Models
{
    public class ResultDataModel
    {
        public string BlockOrUnBlockLetterId { get; set; }

        public static ResultDataModel Create(GeneralVO responseModel)
        {

            if (responseModel == null || responseModel.otherValues == null)
                return null;

            return new ResultDataModel
            {
                BlockOrUnBlockLetterId = responseModel?.otherValues?.GetValue("blockOrUnBlockLetterId"),
            };
        }
    }
}


