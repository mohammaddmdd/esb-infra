using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Bi.InquiryBillVAS.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultDataModel> ResultData { get; set; }
        public static string Set(bool isSuccess, string message, int rsCode, List<Report> responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = ResultDataModel.Set(responseModels)
            }.ToJson();
        }
    }
    public class ResultDataModel
    {
        public string CompanyCode { get; set; }
        public string Name { get; set; }
        public string OrganizationType { get; set; }
        public string Period { get; set; }
        public string PaymentId { get; set; }
        public string BillId { get; set; }
        public string BillAmount { get; set; }
        public string Result { get; set; }
        public string DateTime { get; set; }
        public string TerminalType { get; set; }
        public string RRN { get; set; }
        public string SAB { get; set; }
        public string CardNumber { get; set; }
        public string TerminalId { get; set; }
        public static List<ResultDataModel> Set(List<Report> responseModels)
        {
            return responseModels?.Select(x => new ResultDataModel
            {
                BillAmount = x.BILLAMOUNT,
                CompanyCode = x.COMPANYCODE,
                OrganizationType = x.ORGANIZATIONTYPE,
                BillId = x.BILLID,
                DateTime = x.DATETIME,
                Name = x.NAME,
                CardNumber = x.PAN,
                PaymentId = x.PAYMENTID,
                Period = x.PERIOD,
                Result = x.RESULT,
                RRN = x.RRN,
                SAB = x.SAB,
                TerminalId = x.TERMINAL_ID,
                TerminalType = x.TERMINALTYPE
            }).ToList();
        }
    }
}
