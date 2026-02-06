namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models
{
    public class ImportantSuccessMessage
    {
        public ExceptionMessage ExceptionMessage { get; set; }
        public bool HasMessage => ExceptionMessage != null;

        public void SetMessage(ExceptionMessage exceptionMessage)
        {
            ExceptionMessage = exceptionMessage;
        }
    }
}