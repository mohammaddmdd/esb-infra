namespace Mediator.Shaparak.TransferRequestAggregator.Models.SubModels
{
    public class Error
    {
        public int errorCode { get; set; }

        public string errorDescription { get; set; }

        public string extraData { get; set; }

        public static Error Set(Error error,int index)
        {
            return new Error
            {
                errorCode = error.errorCode,
                errorDescription = error.errorDescription,
                extraData = $"[{index}].{error.extraData}"
            };
        }
    }
}
