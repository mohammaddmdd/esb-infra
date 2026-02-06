namespace Mediator.Ex.Sitaad.Gomrok.WS94.Models.SubModels
{
    public class ResultData
    {
        public bool? Result { get; set; }

        public string Description { get; set; }

        public string FinancialCode { get; set; }

        public string PayeeAccountNumber { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }


        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            var data = response.Result?.Data?.DataResponse;
            return new ResultData
            {
                Result = data?.Result != null ? data.Result : false,
                Description = !string.IsNullOrWhiteSpace(data?.Description) ? data.Description : string.Empty,
                FinancialCode = !string.IsNullOrWhiteSpace(data?.FinancialCode) ? data.FinancialCode : string.Empty,
                PayeeAccountNumber = !string.IsNullOrWhiteSpace(data?.PayeeAccountNumber) ? data.PayeeAccountNumber : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
                Message = !string.IsNullOrWhiteSpace(response.Result?.Data?.ErrorMessage) ? response.Result?.Data?.ErrorMessage : string.Empty,
            };
        }
      
    }
}
