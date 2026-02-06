namespace Mediator.Proxy.Gomrok.WS95.Models.SubModels
{
    public class NixResultData
    {
        public bool? InquiryResponse { get; set; }

        public string Description { get; set; }

        public object BankGuaranteePaymentItems { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }
    }
    public class SitadResultData
    {
        public bool? Result { get; set; }
        public string Description { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }
    }

    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public string Description { get; set; }

        public object BankGuaranteePaymentItems { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }

        public static ResultData Create(NixResultData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                InquiryResponse = data.InquiryResponse != null ? data.InquiryResponse : null,
                BankGuaranteePaymentItems = data.BankGuaranteePaymentItems != null ? data.BankGuaranteePaymentItems : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.Description) ? data.Description : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data.Message) ? data.Message : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(data.TraceId) ? data.TraceId : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(data.Warnings) ? data.Warnings : string.Empty,
            };
        }
        public static ResultData Create(SitadResultData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                InquiryResponse =  data.Result,
                BankGuaranteePaymentItems = string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.Description) ? data.Description : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data.Message) ? data.Message : string.Empty,
                TraceId = string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(data.Warnings) ? data.Warnings : string.Empty,
            };
        }
    }
}
