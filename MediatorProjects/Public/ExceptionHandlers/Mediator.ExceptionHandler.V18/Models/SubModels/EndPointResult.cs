
namespace Mediator.ExceptionHandler.V18.Models.SubModels
{
    public class EstelamChequeEndPointResult
    {
        public string ReturnValue { get; set; }
        public bool HasError { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMsg { get; set; }

        public static EstelamChequeEndPointResult Create(string message, int rscode)
        {
            return new EstelamChequeEndPointResult
            {
                ErrorCode = rscode.ToString(),
                ErrorMsg = message,
                HasError = true,
                ReturnValue = null
            };
        }
    }
    public class EstelamChequeDetailsEndPointResult
    {
        public long? ReturnValue { get; set; }
        public bool? HasError { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMsg { get; set; }

        public static EstelamChequeDetailsEndPointResult Create(string message, int rscode)
        {
            return new EstelamChequeDetailsEndPointResult
            {
                ErrorCode = rscode.ToString(),
                ErrorMsg = message,
                HasError = true,
                ReturnValue = null
            };
        }
        public static EstelamChequeDetailsEndPointResult Create()
        {
            return new EstelamChequeDetailsEndPointResult
            {
                ErrorCode = null,
                ErrorMsg = null,
                HasError = null,
                ReturnValue = null
            };
        }
    }
}
