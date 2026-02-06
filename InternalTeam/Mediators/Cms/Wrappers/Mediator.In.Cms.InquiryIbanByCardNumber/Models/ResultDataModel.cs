namespace Mediator.In.Cms.InquiryIbanByCardNumber.Models
{
    public class InquiryIbanByCardNumberResultData
    {
        public string MainAccountNumber { get; set; }
        public string Iban { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }

    public class ResultDataModel
    {
        public static InquiryIbanByCardNumberResultData Set(ResponseModel response)
        {
            if (response == null)
                return null;

            return new InquiryIbanByCardNumberResultData
            {
                MainAccountNumber = response.MainAccountNumber,
                Iban = response.Iban,
                AccountStatus = response.AccountStatus,
            };
        }
    }
}


