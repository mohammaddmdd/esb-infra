namespace Mediator.Proxy.Gomrok.WS96.Models.SubModels
{
    public class ResponseResultData
    {
        public bool? InquiryResponse { get; set; }

        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }
    }


    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string Message { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public static ResultData Create(ResponseResultData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                InquiryResponse = data.InquiryResponse != null ? data.InquiryResponse : null,
                Result = data.Result != null ? data.Result : null,
                FinancialCode = !string.IsNullOrWhiteSpace(data.FinancialCode) ? data.FinancialCode : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.Description) ? data.Description : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data.Message) ? data.Message : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(data.TraceId) ? data.TraceId : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(data.Warnings) ? data.Warnings : string.Empty,
            };
        }
    }
}
