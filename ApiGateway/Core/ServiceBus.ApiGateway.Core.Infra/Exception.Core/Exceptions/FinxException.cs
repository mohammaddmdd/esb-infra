using System.Net;
using ServiceBus.ApiGateway.Core.Infra.DependencyInjector.Core;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using ServiceBus.ApiGateway.Core.Infra.Logger.Core.Loggers;

namespace ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions
{
    public abstract class FinxException : System.Exception
    {
        private HttpStatusCode _httpStatusCode;

        public HttpStatusCode HttpStatusCode
        {
            get => _httpStatusCode;
            set
            {
                //if (Data["StatusCode"] == null)
                //    Data.Add("StatusCode", (int)value);
                //else
                //    Data["StatusCode"] = (int)value;

                _httpStatusCode = value;
            }
        }

        public ExceptionMessage ExceptionMessage { get; set; }
        public bool IsLogged { get; set; }
        protected FinxException(ExceptionMessage exceptionMessage, HttpStatusCode httpStatusCode, params object[] data)
            : base(exceptionMessage.LogMessage)
        {
            HttpStatusCode = httpStatusCode;
            ExceptionMessage = exceptionMessage;

            if (data.Length % 2 == 0)
                for (int i = 0; i < data.Length; i += 2)
                    Data.Add(data[i], data[i + 1] ?? string.Empty);

            //if (Data["ErrorCode"] == null)
            //    Data.Add("ErrorCode", exceptionMessage.ErrorCode);
            //else
            //    Data["ErrorCode"] = exceptionMessage.ErrorCode;
        }
        public void LogAndThrow()
        {
            IFinxLogger errorLogger = ServiceLocator.Current?.GetInstance<IFinxLoggerFactory>().GetErrorLogger();
            errorLogger?.Error(Message, this);
            IsLogged = errorLogger != null;

            throw this;
        }
    }
}