using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Charging.PurchaseTransaction
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class FaildeResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public IResult Set(Message model)
        {
            if (model == null)
                return null;
            else
            {
                return new FaildeResultModel
                {
                    RsCode = model.RsCode,
                    Message = model.FaMessage,
                    IsSuccess = model.RsCode == 1
                };
            }
        }
    }
    public class SuccessResult : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultModel ResultData { get; set; }
        public IResult Set(Message modelMessage, ResponseModel model)
        {
            if (model == null)
                return null;
            else
            {
                return new SuccessResult
                {
                    RsCode = modelMessage.RsCode,
                    Message = modelMessage.FaMessage,
                    IsSuccess = modelMessage.RsCode == 1,
                    ResultData = new ResultModel().Set(model)
                };
            }
        }
    }
    public class ResultModel
    {
        public string SerialNum { get; set; }
        public string Pin { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string ReceivedDt { get; set; }
        public string Guid { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNameEn { get; set; }
        public string TerminalId { get; set; }

        public ResultModel Set(ResponseModel model)
        {
            if (model == null)
                return null;
            return new ResultModel
            {
                Guid=model.Guid,
                SerialNum = model.SerialNum,
                Pin = model.Pin,                
                TraceNo = model.TraceNo,
                ReferenceNo = model.ReferenceNo,
                ReceivedDt = model.ReceivedDt,
                CompanyName = model.CompanyName,
                CompanyNameEn = model.CompanyNameEn,
                TerminalId = model.TerminalId
            };
        }
    }
}
