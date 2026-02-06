namespace Mediator.Shaparak.SatnaTransferRequest.Start.Models.SubModels
{
    public class InputValidation
    {
        public string ParamName { get; set; }

        public string ParamValue { get; set; }

        public string Message { get; set; }

        public int ErrorCode { get; set; }

        public static InputValidation Create(string paramName, string paramValue, string message, int errorCode)
        {
            return new InputValidation
            {
                ErrorCode = errorCode,
                ParamName = paramName,
                ParamValue = paramValue,
                Message = message
            };
        }
    }
}
