using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.BillReport
{
    public interface IResult
    {
        int RsCode { get; set; }
        string Message { get; set; }
        bool IsSuccess { get; set; }
    }
    public class ResultModel: IResult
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
        public string BillCompany { get; set; }
        public string OrganizationType{ get; set; }
        public string FileNumber { get; set; }
        public string PaymentId { get; set; }        
        public string BillId { get; set; }
        public string Amount { get; set; }
        public string RsCode { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalTypeName{ get; set; }
        public string TerminalType { get; set; }      
        public string RRN { get; set; }
        public string SAN { get; set; }
        public string CardNumber_AccountNumber{ get; set; }

        public static ResultDataModel Set(Report model)
        {
            if (model == null)
                return null;
            return new ResultDataModel
            {
                BillCompany = model.BILLCOMPANY,
                OrganizationType = model.ORGANIZATION_TYPE,
                FileNumber = model.FILE_NUMBER,
                PaymentId = model.PAYMENT_ID,
                BillId = model.BILL_ID,
                Amount = model.AMOUNT,
                RsCode = model.RS_CODE,
                TransactionDate = model.RECEIVEDDT.CheckPersianDateReturnByFormat(),
                TerminalTypeName = model.TERMINAL_TYPE_NAME,
                TerminalType = model.TERMINAL_TYPE,
                RRN = model.RRN,
                SAN = model.SAN,
                CardNumber_AccountNumber = model.CARDNUM_ACCOUNTNUM
            };
        }
    }
}
