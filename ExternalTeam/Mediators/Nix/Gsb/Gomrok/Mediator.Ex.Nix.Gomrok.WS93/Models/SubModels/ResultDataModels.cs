namespace Mediator.Ex.Nix.Gomrok.WS93.Models.SubModels
{
    public class ResultData
    {
        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string TraceId { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }

        public static ResultData Create(DataModel data, string warnings = null, string traceId = null)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                PayeeAccountNumber = !string.IsNullOrWhiteSpace(data?.Data?.PayeeAccountNumber) ? data.Data.PayeeAccountNumber : string.Empty,
                FinancialCode = !string.IsNullOrWhiteSpace(data?.Data?.FinancialCode) ? data.Data.FinancialCode : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data?.Data?.Description) ? data.Data.Description : string.Empty,
                Result = data?.Data?.Result != null ? data.Data.Result : null,
                Message = !string.IsNullOrWhiteSpace(data?.ErrorMessage) ? data.ErrorMessage : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(warnings) ? warnings : string.Empty,
                TraceId = !string.IsNullOrWhiteSpace(traceId) ? traceId : string.Empty,
            };
        }
    }
}
