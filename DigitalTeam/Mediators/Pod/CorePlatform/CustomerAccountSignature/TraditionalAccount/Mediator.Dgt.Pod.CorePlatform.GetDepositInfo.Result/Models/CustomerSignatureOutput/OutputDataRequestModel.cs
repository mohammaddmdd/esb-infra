namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.CustomerSignatureOutput
{
    public class OutputDataRequest
    {
        public string CustomerNumber { get; set; }

        public static OutputDataRequest Create(string data)
        {
            if (data == null)
                return null;

            return new OutputDataRequest()
            {
                CustomerNumber = data
            };
        }


    }
}
