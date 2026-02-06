using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.SearchSatnaDetails.Models
{

    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public int? Count { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }

        public static string Set(Message message, C2CReturnVOs responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                Count = responseModel?.Count,
                ResultData = Result.Set(responseModel?.C2CReturnVOList?.C2CReturnVO)
            }.ToJson();
        }
    }

    public class Result
    {
        public string SourceReturnDepositNumber { get; set; }
        public string SourceCustomerNumber { get; set; }
        public string SourceName { get; set; }
        public string SourceLastName { get; set; }
        public string Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationBankName { get; set; }
        public string DestinationBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string SendDate { get; set; }
        public string SendTime { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SourceIban { get; set; }
        public string DueDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankSwiftCode { get; set; }
        public string SenderDepositNumber { get; set; }

        public static List<Result> Set(List<C2CReturnVO> responseModel)
        {
            return responseModel?.Select(item => new Result
            {
                SourceReturnDepositNumber = item.SenderReturnDepositNumber,
                SourceCustomerNumber = item.SenderCustomerNumber,
                SourceName = item.SenderName,
                SourceLastName = item.SenderLastName,
                Amount = item.Cost,
                RecieverName = item.RecieverName,
                RecieverLastName = item.RecieverLastName,
                DestinationBankName = item.DestBankName,
                DestinationBranchName = item.DestBranchName,
                RecieverDepositNumber = item.RecieverDepositNumber,
                UserReferenceNumber = item.UserReferenceNumber,
                ReferenceNumber = item.ReferenceNumber,
                CreationTime = item.CreationTime,
                CreationDate = item.CreationDate,
                UserName = item.UserName,
                SendDate = item.SendDate,
                SendTime = item.SendTime,
                StatusCode = item.StatusCode,
                StatusValue = item.StatusValue,
                TransactionChannelType = item.TransactionChannelType,
                SourceIban = item.SenderIban,
                DueDate = item.DueDate,
                DocumentNumber = item.DocumentNumber,
                TransactionNumber = item.TransactionNumber,
                DestinationBankCode = item.DestBankCode,
                DestinationBankSwiftCode = item.DestBankSwiftCode,
                SenderDepositNumber = item.SenderDepositNumber
            }).ToList();
        }
    }
}
