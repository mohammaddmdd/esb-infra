using Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetStreamReports.Models.ResultModels
{
    public class ResultAdditional
    {
        public long? Offset { get; set; }

        public long? Limit { get; set; }

        public long? LastPage { get; set; }

        public long? TotalItems { get; set; }

        public static ResultAdditional Create(ResponseAdditional data)
        {
            if (data == null)
                return null;

            return new ResultAdditional()
            {
                Offset = data.Offset,
                Limit = data.Limit,
                LastPage = data.LastPage,
                TotalItems = data.TotalItems
            };
        }
    }
}