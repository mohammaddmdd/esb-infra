namespace Mediator.Ex.Sitaad.Gomrok.WS99.Models.SubModels
{
    public class ResultData
    {
        public bool? InquiryResponse { get; set; }

        public string BankGuaranteeNo { get; set; }

        public string Description { get; set; }

        public string Warnings { get; set; }

        public string Message { get; set; }

        public static ResultData Create(Response  response)
        {
            if (response is null)
                return null;

            var data = response.Result?.Data;
            return new ResultData
            {
                BankGuaranteeNo = !string.IsNullOrWhiteSpace(data?.InnerData?.BankGuaranteeNo) ? data.InnerData.BankGuaranteeNo : string.Empty,
                Description = !string.IsNullOrWhiteSpace(data?.InnerData?.Description) ? data.InnerData.Description : string.Empty,
                InquiryResponse = data?.InnerData?.InquiryResponse != null ? data.InnerData.InquiryResponse : false,                
                Warnings = !string.IsNullOrWhiteSpace(response.Warnings) ? response.Warnings : string.Empty,
                Message = !string.IsNullOrWhiteSpace(data?.ErrorMessage) ? data.ErrorMessage : string.Empty
            };
        }
    }
}
