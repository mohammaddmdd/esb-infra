using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models
{
    public static class NewResult
    {
        public static GetTashilat_TraceCDResult EndPointResponse { get; set; }
        public static bool IsSuccess { get; set; }
        public static string Message { get; set; }
        public static int RsCode { get; set; }
        public static string ResultData { get; set; }
        public static object Create(GetTashilat_TraceCDResult getTashilat_TraceCDResult, Message message,string result)
        {
            return new
            {
                EndPointResponse = getTashilat_TraceCDResult,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = result,
            };
        }
    }

    public class OldResult
    {
        public GetTraceCDResult EndPointResponse { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string ResultData { get; set; }
        public static object Create(GetTraceCDResult getTashilat_TraceCDResult, Message message, string result)
        {
            return new
            {
                EndPointResponse = getTashilat_TraceCDResult,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = result,
            };
        }
    }
}
