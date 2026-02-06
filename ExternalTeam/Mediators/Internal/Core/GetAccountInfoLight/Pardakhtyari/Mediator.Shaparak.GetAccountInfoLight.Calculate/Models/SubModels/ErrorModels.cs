namespace Mediator.Shaparak.GetAccountInfoLight.Calculate.Models.SubModels
{
    public class Error
    {
        public int errorCode { get; set; }

        public string errorDescription { get; set; }

        public string extraData { get; set; }

        public static Error Set(int errorCode, string errorDescription, string extraData)
        {
            return new Error
            {
                errorCode = errorCode,
                errorDescription = errorDescription,
                extraData = extraData
            };
        }
    }
    
}
