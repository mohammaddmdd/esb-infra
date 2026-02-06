using Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models.ResultModels
{
    public class ResultPromissory
    {
        public ResultPromissoryRequirement Requirement { get; set; }
        public ResultPromissoryValue Value { get; set; }

        public static ResultPromissory Create(ResponsePromissory data)
        {
            if (data == null)
                return null;

            return new ResultPromissory
            {
                Requirement = ResultPromissoryRequirement.Create(data.Requirement),
                Value = ResultPromissoryValue.Create(data.Value)
            };
        }
    }
}
