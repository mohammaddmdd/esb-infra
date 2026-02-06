namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels
{
    public class ResultData
    {
        public bool? Result { get; set; }
        public bool? InquiryResponse { get; set; }
        public string Description { get; set; }
        public string BankGuaranteeNo { get; set; }
        public string FinancialCode { get; set; }
        public string Warnings { get; set; }
        public string Message { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null) return null;

            var data = response.Result?.Data;

            return new ResultData
            {
                Result = data?.InnerData?.Result != null ? data.InnerData.Result : false,
                InquiryResponse = data?.InnerData?.InquiryResponse != null ? data.InnerData.InquiryResponse : false,
                Description = !string.IsNullOrWhiteSpace(data?.InnerData?.Description) ? data.InnerData.Description : string.Empty,
                FinancialCode = !string.IsNullOrWhiteSpace(data?.InnerData?.FinancialCode) ? data.InnerData.FinancialCode : string.Empty,
                BankGuaranteeNo = !string.IsNullOrWhiteSpace(data?.InnerData?.BankGuaranteeNo) ? data.InnerData.BankGuaranteeNo : string.Empty,
                Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data?.ErrorMessage) ? data.ErrorMessage : string.Empty,
            };
        }
    }
}
