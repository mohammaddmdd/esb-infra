using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SepahTransferMoney.Start.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string UID { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }

        public static ResultModel Set(int rsCode, string uid, GeneralVO model)
        {
            return new ResultModel
            {
                IsSuccess = rsCode == 1,
                RsCode = rsCode,
                Message = model.errorMessage,
                UID = uid
            };
        }
    }

}
