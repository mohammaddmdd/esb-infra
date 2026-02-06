using Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.Models.ResultModels
{
    public class ResultBaseCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultBaseCurrency Create(ResponseBaseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultBaseCurrency()
            {
                Name = data.Name,
                Code= data.Code
            };
        }
    }
}
