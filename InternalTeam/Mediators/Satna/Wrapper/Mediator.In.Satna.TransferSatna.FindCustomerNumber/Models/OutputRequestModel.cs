namespace Mediator.In.Satna.TransferSatna.FindCustomerNumber.Models
{
    public static class OutputRequestModel
    {
        public static GetCustomerDepositInfoLight CreateGetCustomerDepositInfoLight(InputRequestModel inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new GetCustomerDepositInfoLight()
            {
                DepositNumOrIban = !string.IsNullOrEmpty(inputRequest.SourceDepNum) ? inputRequest.SourceDepNum : inputRequest.SenderReturnDepositNumber
            };
        }
    }
}
