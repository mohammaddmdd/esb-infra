using ResultData = Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Models.SubModels.ResultData;

namespace Mediator.Ex.In.ModernBanking.SignatureChequeNotify.Order.Models
{
    public class InputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }
       
        public ResultData ResultData { get; set; }       
    }
}
