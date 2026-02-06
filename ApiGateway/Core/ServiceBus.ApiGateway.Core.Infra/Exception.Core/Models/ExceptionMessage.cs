namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models
{
    public class ExceptionMessage
    {
        public string ErrorCode { get; set; }
        public string LogMessage { get; set; }
        public string UserMessage { get; }
        public string UserMessageName { get; set; }
        public dynamic[] Parameters { get; }

        public override string ToString() => ErrorCode;

        public ExceptionMessage(string errorCode, string message)
        {
            LogMessage = message;
            ErrorCode = errorCode;
            UserMessage = message;
            UserMessageName = string.Empty;
            Parameters = null;
        }

        //public ExceptionMessage(string errorCode, string logMessage, string userMessage)
        //{
        //    LogMessage = logMessage;
        //    ErrorCode = errorCode;
        //    UserMessage = userMessage;
        //    UserMessageName = string.Empty;
        //    Parameters = null;
        //}

        public ExceptionMessage(string errorCode, string logMessage, string userMessage, string userMessageName = "")
        {
            LogMessage = logMessage;
            ErrorCode = errorCode;
            UserMessage = userMessage;
            UserMessageName = userMessageName;
            Parameters = null;
        }

        //public ExceptionMessage(string errorCode, string logMessage, string userMessage, dynamic[] parameters = null)
        //{
        //    LogMessage = logMessage;
        //    ErrorCode = errorCode;
        //    UserMessage = userMessage;
        //    Parameters = parameters;
        //    UserMessageName = string.Empty;
        //}
        

        //public string GeneratedLogMessage
        //{
        //    get
        //    {
        //        return Parameters != null && Parameters.Any()
        //            ? string.Format(LogMessage, Parameters.Select(x => x.ToString()).ToArray())
        //            : LogMessage;
        //    }
        //}
    }
}