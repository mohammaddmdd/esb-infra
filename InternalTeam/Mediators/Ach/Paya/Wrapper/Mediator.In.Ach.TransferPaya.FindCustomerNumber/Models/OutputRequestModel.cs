namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber.Models
{
    public static class OutputRequestModel
    {
        public static GetCustomerDepositInfoLight CreateGetCustomerDepositInfoLight(NewPayaInputRequestModel inputRequest)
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
