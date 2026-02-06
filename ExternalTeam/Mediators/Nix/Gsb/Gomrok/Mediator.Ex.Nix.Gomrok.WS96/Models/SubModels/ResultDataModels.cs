namespace Mediator.Ex.Nix.Gomrok.WS96.Models.SubModels
{

    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public static ResultData Create(Data data, string traceId = null, string warning = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                InquiryResponse = data.InnerData?.InquiryResponse != null ? data.InnerData?.InquiryResponse : null,
                Result = data.InnerData?.Result != null ? data.InnerData?.Result : null,
                FinancialCode = !string.IsNullOrWhiteSpace(data.InnerData?.FinancialCode) ? data.InnerData?.FinancialCode : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.InnerData?.Description) ? data.InnerData?.Description : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data.ErrorMessage) ? data.ErrorMessage : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(traceId) ? traceId : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(warning) ? warning : string.Empty,
            };
        }
    }
}
