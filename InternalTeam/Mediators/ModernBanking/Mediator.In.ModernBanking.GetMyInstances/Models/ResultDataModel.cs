using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetMyInstances.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public int? PageSize { get; set; }
        public int? PageNumber { get; set; }
        public int? Total { get; set; }
        public List<UserData> UserData { get; set; }
        public static ResultDataModel Create(ResponseModelSuccess responseModel, string transactionTypeCode)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                PageNumber = responseModel.Instances?.PageNumber,
                PageSize = responseModel.Instances?.PageSize,
                Total = responseModel.Instances?.Total,
                UserData = responseModel.UserData?.Select(x => new UserData() { Name = x.Name, NationalCode = x.NationalCode }).ToList(),
                Result = CreateResult(responseModel, transactionTypeCode)
            };
        }

        private static List<Result> CreateResult(ResponseModelSuccess responseModel, string transactionTypeCode)
        {

            return responseModel.Instances?.Results?.Select(x => new Result()
            {
                Id = x.Id,
                WorkflowDesignId = x.WorkflowDesignId,
                Starter = x.Starter,
                DesignData = new DesignData() { DepositNumber = x.DesignData?.DepositNumber },
                CurrentStateName = x.CurrentStateName,
                Status = x.Status,
                StartTimestamp = !string.IsNullOrEmpty(x.StartTimestamp) ?
               new PersianDateTimeHelper(DateTime.Parse(x.StartTimestamp)).ToString("yyyy/MM/dd HH:mm:ss") : null,
                RowVersion = x.RowVersion,
                Data = transactionTypeCode == "1" ?
                 new DataResultTransferMoney()
                 {
                     SourceDeposit = x?.Data?.SourceDeposit,
                     DestinationDeposit = x?.Data?.DestinationDeposit,
                     Amount = x?.Data?.Amount,
                     SourceComment = x?.Data?.SourceComment,
                     DestinationComment = x?.Data?.DestinationComment,
                     PaymentId = x?.Data?.PaymentId
                 } : transactionTypeCode == "2" ?
                 (DataResult)new DataResultPaya()
                 {
                     SourceDeposit = x?.Data?.SourceDeposit,
                     DestinationDeposit = x?.Data?.DestinationIban,
                     Amount = x?.Data?.Amount,
                     SourceComment = x?.Data?.SourceComment,
                     DestinationComment = x?.Data?.DestinationComment,
                     DestinationFirstName = x?.Data?.DestinationFirstName,
                     DestinationLastName = x?.Data?.DestinationLastName,
                     PaymentId = x?.Data?.PaymentId,
                     CentralBankTransferDetailType = x?.Data?.CentralBankTransferDetailType
                 } : transactionTypeCode == "3" ?
                  (DataResult)new DataResultSatna()
                  {
                      SourceDeposit = x?.Data?.SourceDeposit,
                      DestinationDeposit = x?.Data?.DestinationIban,
                      Amount = x?.Data?.Amount,
                      SourceComment = x?.Data?.Comment,
                      DestinationFirstName = x?.Data?.DestinationFirstName,
                      DestinationLastName = x?.Data?.DestinationLastName,
                      PaymentId = x?.Data?.InstructionId,
                      CentralBankTransferDetailType = x?.Data?.CentralBankTransferDetailType
                  } :
                  (DataResult)new BatchPayaResponseData()
                  {
                      SourceDeposit = x?.Data?.SourceDeposit,
                      Amount = x?.Data?.TotalAmount.ToString(),
                      SourceComment = x?.Data?.SourceComment,
                      DestinationComment = x?.Data?.Comment,
                      CentralBankTransferDetailType = x?.Data?.CentralBankTransferDetailType,
                      BatchPayaInfos = x?.Data?.BatchPayaInfos.Select(batchPayaInfo => new BatchPayaInfoModel
                      {
                          Comment = batchPayaInfo?.Comment,
                          PaymentId = batchPayaInfo?.PaymentId,
                          BankName = batchPayaInfo?.BankName,
                          IbanNumber = batchPayaInfo?.ShebaNumber,
                          FirstName = batchPayaInfo?.FirstName,
                          LastName = batchPayaInfo?.LastName,
                          TrxAmount = batchPayaInfo?.Amount,
                          RowId = batchPayaInfo?.RowId,
                      }).ToList(),
                      TransactionId = x?.Data.FileUniqueIdentifier,
                  },

                TransactionData = (transactionTypeCode == "1" && string.IsNullOrEmpty(x.ResultData?.TransactionNumber) && string.IsNullOrEmpty(x.ResultData?.DocNumber)) ? null :
               (transactionTypeCode == "1" && (!string.IsNullOrEmpty(x.ResultData?.TransactionNumber) || !string.IsNullOrEmpty(x.ResultData?.DocNumber))) ?
                (TransactionData)new TransactionDataTransferMoney()
                {
                    TransactionNumber = x.ResultData?.TransactionNumber,
                    DocNumber = x.ResultData?.DocNumber
                } :
               ((transactionTypeCode == "2" || transactionTypeCode == "3") && (!string.IsNullOrEmpty(x.ResultData?.ReferenceNumber))) ?
                (TransactionData)new TransactionDataPayaSatna() { ReferenceNumber = x.ResultData?.ReferenceNumber } :
                (transactionTypeCode == "4" && x.ResultData != null ) ?
                (TransactionData)new TransactionDataResults()
                {
                    TransactionDataResult = x.ResultData?.PayaDetails?.Select(y => new TransactionDataResult
                    {
                        BatchNumber = y.BatchNumber,
                        BatchTransferId = y.BatchTransferId,
                        PayaDetail = new PayaDetailResult
                        {
                            Comment = y.PayaDetail?.Comment,
                            PaymentId = y.PayaDetail?.PaymentId,
                            BankName = y.PayaDetail?.BankName,
                            IbanNumber = y.PayaDetail?.ShebaNumber,
                            FirstName = y.PayaDetail?.FirstName,
                            LastName = y.PayaDetail?.LastName,
                            FullName = y.PayaDetail?.FullName,
                            TrxAmount = y.PayaDetail?.Amount,
                            RowId = y.PayaDetail?.RowId,
                        },
                        TransactionCode = y.TransactionCode,
                        IsSuccess = y.IsSuccess,
                        Message = y.Message,
                    }).ToList(),
                }
                : null
            }).ToList();

        }
        public static List<ErrorItem> GenerateErrorListItem(ResponseModelFailed responseModelFailed)
        {
            if (responseModelFailed == null || responseModelFailed.Validations == null) return null;
            var errorList = new List<ErrorItem>();
            foreach (var validation in responseModelFailed.Validations)
                foreach (var item in validation.Value)
                {
                    var pName = validation.Key?.Split('.').ToList();
                    string newParamPath;
                    if (pName.FirstOrDefault().ToLower().Equals("input", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        pName.RemoveAt(0);
                        newParamPath = string.Join(".", pName);
                    }
                    else
                        newParamPath = validation.Key;

                    errorList.Add(new ErrorItem { Code = 1038, Desc = item, ParamPath = newParamPath, ParamName = pName.LastOrDefault() });
                }
            return errorList;

        }
    }
    public class Result
    {
        public int Id { get; set; }
        public int WorkflowDesignId { get; set; }
        public string Starter { get; set; }
        public string CurrentStateName { get; set; }
        public int Status { get; set; }
        public string StartTimestamp { get; set; }
        public DesignData DesignData { get; set; }
        public DataResult Data { get; set; }
        public TransactionData? TransactionData { get; set; }
        public string RowVersion { get; set; }
    }
    public class DataResult
    {
        public string SourceDeposit { get; set; }

        public string Amount { get; set; }
        
        public string SourceComment { get; set; }
    }
    public class DataResultTransferMoney : DataResult
    {
        public string DestinationComment { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }
    public class DataResultPaya : DataResult
    {
        public string DestinationComment { get; set; }
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }
    public class DataResultSatna : DataResult
    {
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }

    public class UserData
    {
        public string Name { get; set; }
        public string NationalCode { get; set; }

    }

    public class TransactionData
    {
    }
    public class TransactionDataTransferMoney : TransactionData
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }
    }
    public class TransactionDataPayaSatna : TransactionData
    {
        public string ReferenceNumber { get; set; }
    }
    public class DesignData
    {
        public string DepositNumber { get; set; }
    }

    public class BatchPayaResponseData : DataResult
    {
        public string DestinationComment { get; set; }
        public List<BatchPayaInfoModel> BatchPayaInfos { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string TransactionId { get; set; }
    }

    public class BatchPayaInfoModel
    {
        public string Comment { get; set; }
        public string PaymentId { get; set; }
        public string BankName { get; set; }
        public string IbanNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string TrxAmount { get; set; }
        public string RowId { get; set; }
    }

    public class TransactionDataResults : TransactionData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<TransactionDataResult> TransactionDataResult { get; set; }
    }

    public class PayaDetailResult
    {
        public string Comment { get; set; }
        public string PaymentId { get; set; }
        public string BankName { get; set; }
        public string IbanNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string TrxAmount { get; set; }
        public string RowId { get; set; }
    }
    public class TransactionDataResult
    {
        public int BatchTransferId { get; set; }
        public int BatchNumber { get; set; }
        public PayaDetailResult PayaDetail { get; set; }
        public string TransactionCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
}