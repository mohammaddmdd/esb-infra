using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.ChargeReport
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class ResultModel : IResult
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public IEnumerable<ResultDataModel> ResultData { get; set; }

        public static IResult Set(Message modelMessage, ResponseModel model)
        {
            if (model == null)
                return null;
            else
            {
                return new ResultModel
                {
                    RsCode = modelMessage.RsCode,
                    Message = modelMessage.FaMessage,
                    IsSuccess = modelMessage.RsCode == 1,
                    ResultData = model.Report?.Select(ResultDataModel.Set).ToList()
                };
            }
        }
    }
    public class ResultDataModel
    {
        public string ChargeAmount { get; set; }
        public string ChargeProduct { get; set; }
        public string RsCode { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalTypeName { get; set; }
        public string TerminalType { get; set; }
        public string RRN { get; set; }
        public string SAN { get; set; }
        public string CardNumber { get; set; }
        public string MobileNumber { get; set; }

        public static ResultDataModel Set(Report model)
        {
            if (model == null)
                return null;
            return new ResultDataModel
            {
                ChargeAmount = model.CHARGE_AMOUNT,
                ChargeProduct =  string.IsNullOrWhiteSpace(model.CHARG_PRODUCT)?model.BILLPRODUCT:model.CHARG_PRODUCT,
                RsCode = model.RS_CODE,
                TransactionDate = model.RECEIVEDDT.CheckPersianDateReturnByFormat(),
                TerminalTypeName = model.TERMINAL_TYPE_NAME,
                TerminalType = model.TERMINALTYPE,
                RRN = model.RRN,
                SAN = model.SAN,
                CardNumber = model.CARDNUMBER,
                MobileNumber = model.PHONE_NUMBER
            };
        }
    }
}
