namespace Mediator.In.Sayah.AddAccountOwnerV2.GetCustomerDepositsInfoByNationalCode.Models
{
    public class GetCustomerDepositsInfoOutputRequestModel
    {
        public static GetCustomerDepositsInfoInputRequestModel CreateGetCustomerDepositsInfoRequestModel(InputRequestModel inputRequestModel)
        {
            var nationalCode = !string.IsNullOrEmpty(inputRequestModel.Customer.NationalCd) ? inputRequestModel.Customer.NationalCd : inputRequestModel.Customer.LegalId;

            return new GetCustomerDepositsInfoInputRequestModel()
            {
                NationalCode = nationalCode,
            };
        }
    }
}
