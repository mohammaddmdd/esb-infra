using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Helpers;
using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.OutputRequestModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models
{
    public class OutputRequest
    {

        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "depositOrIban" , inputRequest.DepositOrIban },
                { "accountUsageType" , inputRequest.AccountUsageType },

            };
            CommonHelper.AddOnNotNullOrEmpty(queryString, "date", inputRequest.Date);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "amount", inputRequest.Amount.ToSafeString());

            if (inputRequest.MetaData != null)
                CommonHelper.AddOnNotNullOrEmpty(queryString, "metadata", OutputMetaData.Create(inputRequest.MetaData).ToSafeJson());


            return queryString;
        }

    }
}
