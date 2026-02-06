using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit
{
    public class ResultBlockCredit
    {
        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public ResultBlockCreditData Result { get; set; }

        public static ResultBlockCredit Create(ResponseBlockCreditData response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultBlockCredit
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = ResultBlockCreditData.Create(response.Result)
            };
        }
    }
}
