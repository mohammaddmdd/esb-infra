namespace Mediator.Ex.Nix.Gomrok.WS98.Models.SubModels
{
    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public string BankGuaranteeNo { get; set; }

        public string Description { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public static ResultData Create(Data data, string warnings, string traceId = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                InquiryResponse = data.InquiryResponse != null ? data.InquiryResponse : null,
                BankGuaranteeNo = !string.IsNullOrWhiteSpace(data.BankGuaranteeNo) ? data.BankGuaranteeNo : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data.ErrorMessage) ? data.ErrorMessage : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.Description) ? data.Description : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(warnings) ? warnings : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(traceId) ? traceId : string.Empty
            };
        }
    }
}
