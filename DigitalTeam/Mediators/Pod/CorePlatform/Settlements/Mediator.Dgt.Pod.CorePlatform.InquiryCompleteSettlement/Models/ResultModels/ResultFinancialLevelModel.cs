using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultFinancialLevel
    {
        public string Level { get; set; }

        public string LevelName { get; set; }

        public long? Value { get; set; }

        public static ResultFinancialLevel Create(ResponseFinancialLevel data)
        {
            if (data == null)
                return null;

            return new ResultFinancialLevel()
            {
                Level = data.Level,
                LevelName = data.LevelName,
                Value = data.Value
            };
        }
    }
}