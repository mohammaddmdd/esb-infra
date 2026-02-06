namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInBlacklistByCustomerNumber.Models
{
    public class CheckIsInBlacklistOutputRequestModel
    {
        public static CheckIsInBlacklistInputRequest CreateCheckIsInBlacklistRequestModel(InputRequestModel inputRequestModel)
        {
            var nationalCode = !string.IsNullOrEmpty(inputRequestModel.Customer.NationalCd) ? inputRequestModel.Customer.NationalCd : inputRequestModel.Customer.LegalId;
            
            bool iIsReal = inputRequestModel.Customer.CustomerType == "1" || inputRequestModel.Customer.CustomerType == "3";

            return new CheckIsInBlacklistInputRequest()
            {
                NationalCode = nationalCode,
                IsReal = iIsReal
            };
        }
    }
}
