namespace Test.Unit.Mediators.Cbi.Chakad.Cartable.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }

        public static ResultDataTest Create(string requestTrcaeId)
        {
            return new ResultDataTest
            {
                RequestTraceId = requestTrcaeId,
            };
        }
    }

    public class SuccessResultDataTest : ResultDataTest
    {
        public string SayadId { get; set; }

        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string FromIban { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public long? BankCode { get; set; }

        public long? BranchCode { get; set; }

        public string Currency { get; set; }

        public int? ChequeType { get; set; }

        public int? ChequeMedia { get; set; }

        public int? ChequeStatus { get; set; }

        public int? GuaranteeStatus { get; set; }

        public int? BlockStatus { get; set; }

        public int? Locked { get; set; }

        public string Shared { get; set; }

        public static SuccessResultDataTest Create(ResponseTest response, string requestTrcaeId)
        {
            if (response is null)
                return null;

            return new SuccessResultDataTest
            {
                RequestTraceId = requestTrcaeId,
                Amount = response.Amount,
                BankCode = response.BankCode,
                BlockStatus = response.BlockStatus,
                BranchCode = response.BranchCode,
                ChequeMedia = response.ChequeMedia,
                ChequeStatus = response.ChequeStatus,
                ChequeType = response.ChequeType,
                Currency = response.Currency,
                Description = response.Description,
                DueDate = response.DueDate,
                FromIban = response.FromIban,
                GuaranteeStatus = response.GuaranteeStatus,
                Locked = response.Locked,
                SayadId = response.SayadId,
                SerialNo = response.SerialNo,
                SeriesNo = response.SeriesNo,
                Shared = response.Shared,
            };
        }
    }
}
