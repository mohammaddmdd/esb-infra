using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultWallet : ResultBaseCurrency
    {
        public static ResultWallet Create(ResponseWallet data)
        {
            if (data == null)
                return null;

            return new ResultWallet()
            {
                Code = data.Code,
                Name = data.Name
            };
        }
    }
}
