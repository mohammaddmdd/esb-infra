

using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.GetBusinessInfoResponses;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.CustomerSignatureOutput
{
    public class OutputRequest
    {
        public List<OutputDataRequest> Outputs { get; set; }

        public static OutputRequest Create(Response data)
        {
            if (data == null)
                return null;

            return new OutputRequest()
            {
                Outputs = data.ResultData.CustomerPortions?.Select(x => OutputDataRequest.Create(x.CustomerNumber)).ToList()
            };
        }
    }
}
