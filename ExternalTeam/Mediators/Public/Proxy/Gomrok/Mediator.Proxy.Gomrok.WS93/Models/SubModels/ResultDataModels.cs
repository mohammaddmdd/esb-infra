namespace Mediator.Proxy.Gomrok.WS93.Models.SubModels
{
    public class NixResultData
    {
        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }
    }

    public class ResultData
    {
        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }

        public static ResultData Create(NixResultData data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                PayeeAccountNumber = !string.IsNullOrWhiteSpace(data.PayeeAccountNumber) ? data.PayeeAccountNumber : string.Empty,
                FinancialCode = !string.IsNullOrWhiteSpace(data.FinancialCode) ? data.FinancialCode : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data.Description) ? data.Description : string.Empty,
                Result = data.Result != null ? data.Result : null,
                Message = !string.IsNullOrWhiteSpace(data.Message) ? data.Message : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(data.Warnings) ? data.Warnings : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(data.TraceId) ? data.TraceId : string.Empty,
            };
        }
    }
}

