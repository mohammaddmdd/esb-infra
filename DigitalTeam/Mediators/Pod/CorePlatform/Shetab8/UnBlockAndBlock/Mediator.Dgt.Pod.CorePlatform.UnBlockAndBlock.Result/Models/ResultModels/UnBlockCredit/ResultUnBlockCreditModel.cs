using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.UnBlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.UnBlockCredit
{
    public class ResultUnBlockCredit
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public bool? Result { get; set; }

        public static ResultUnBlockCredit Create(ResponseUnBlockCreditData response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultUnBlockCredit
            {
                Ott = response.Ott,
                Count = response.Count,
                ReferenceNumber = response.ReferenceNumber,
                Result = response.Result
            };
        }
    }
}
