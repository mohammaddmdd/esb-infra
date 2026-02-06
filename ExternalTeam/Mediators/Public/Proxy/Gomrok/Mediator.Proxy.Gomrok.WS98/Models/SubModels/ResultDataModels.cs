namespace Mediator.Proxy.Gomrok.WS98.Models.SubModels
{
    public class NixResultData
    {
        public bool? InquiryResponse { get; set; }

        public string BankGuaranteeNo { get; set; }

        public string Description { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }
    }
    public class SitadResultData
    {
        public bool? Result { get; set; }
        public string BankGuaranteeNo { get; set; }
        public string Description { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }
    }

    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public string BankGuaranteeNo { get; set; }

        public string Description { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public static ResultData Create(NixResultData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                InquiryResponse = response.InquiryResponse != null ? response.InquiryResponse : null,
                BankGuaranteeNo = !string.IsNullOrWhiteSpace(response.BankGuaranteeNo) ? response.BankGuaranteeNo : string.Empty,
                Description = !string.IsNullOrWhiteSpace(response.Description) ? response.Description : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(response.TraceId) ? response.TraceId : string.Empty,
                Message = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : string.Empty,
            };
        }
        public static ResultData Create(SitadResultData response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                InquiryResponse = response.Result,
                BankGuaranteeNo = !string.IsNullOrWhiteSpace(response.BankGuaranteeNo) ? response.BankGuaranteeNo : string.Empty,
                Description = !string.IsNullOrWhiteSpace(response.Description) ? response.Description : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
                TraceId = string.Empty,
                Message = !string.IsNullOrWhiteSpace(response.Message) ? response.Message : string.Empty,
            };
        }
    }
}
