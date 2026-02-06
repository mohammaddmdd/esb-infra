namespace Mediator.In.Satna.SearchSatnaDetails.FindSourceIban.Models
{
    public class OutputRequestModel
    {
        public static GetIbanByDepositNumberInputRequestModel CreateGetIbanByDepositNumberRequestModel(InputRequestModel inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new GetIbanByDepositNumberInputRequestModel()
            {
                DepositNumber =  inputRequest.SourceDepositNumberOrIban
            };
        }
    }
}
