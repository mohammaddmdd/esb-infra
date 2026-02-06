namespace Mediator.Ex.Nix.Gomrok.WS95.Models.SubModels
{
    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public string Description { get; set; }

        public object BankGuaranteePaymentItems { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public static ResultData Create(Data data, string traceId = null, string warning = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                InquiryResponse = data?.InnerData?.InquiryResponse != null ? data.InnerData.InquiryResponse : null,
                BankGuaranteePaymentItems = data?.InnerData?.BankGuaranteePaymentItems != null ? data.InnerData.BankGuaranteePaymentItems : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data?.InnerData?.Description) ? data.InnerData.Description : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data?.ErrorMessage) ? data.ErrorMessage : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(traceId) ? traceId : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(warning) ? warning : string.Empty,
            };
        }
    }
}
