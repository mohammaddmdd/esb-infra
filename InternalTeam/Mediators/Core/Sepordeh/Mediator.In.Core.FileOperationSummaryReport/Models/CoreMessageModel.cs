namespace Mediator.In.Core.FileOperationSummaryReport.Models
{
    internal class CoreMessage
    {
        public string RsCode { get; set; }

        public string ErrorMessage { get; set; }

        public static CoreMessage Create(string rsCode, string errorMessage)
        {
            return new CoreMessage()
            {
                ErrorMessage = errorMessage,
                RsCode = rsCode
            };
        }
    }
}