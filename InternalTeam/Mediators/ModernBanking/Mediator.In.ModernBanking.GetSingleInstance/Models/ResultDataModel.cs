using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetSingleInstance.Models
{
    public class ResponseData
    {
        public string SourceDeposit { get; set; }
        public string DestinationDeposit { get; set; }
        public string Amount { get; set; }
        public string SourceComment { get; set; }
        public string PaymentId { get; set; }
    }

    public class TransferMoneyResponseData : ResponseData
    {
        public string DestinationComment { get; set; }
    }

    public class PayaResponseData : ResponseData
    {
        public string DestinationComment { get; set; }
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public string CentralBankTransferDetailType { get; set; }
    }

    public class SatnaResponseData : ResponseData
    {
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public string CentralBankTransferDetailType { get; set; }
    }

    public class BatchPayaResponseData : ResponseData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        private new string DestinationDeposit { get; set; }

        public string DestinationComment { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        private new string PaymentId { get; set; }

        public List<BatchPayaInfoModel> BatchPayaInfos { get; set; }

        public string CentralBankTransferDetailType { get; set; }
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

    public class DesignDataModel
    {
        public string DepositNumber { get; set; }
    }

    public interface ITransactionData { };

    public class PayaSatnaTransactionData : ITransactionData
    {
        public string ReferenceNumber { get; set; }
    }

    public class TransferMoneyTransactionData : ITransactionData
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }
    }

    public class BatchPayaTransactionData : ITransactionData
    {
        public List<PayaTransactionData> TransactionDataResult { get; set; }
    }

    public class PayaTransactionData
    {
        public int? BatchTransferId { get; set; }
        public int? BatchNumber { get; set; }
        public string TransactionCode { get; set; }
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public PayaDetailModel PayaDetail { get; set; }
    }

    public class PayaDetailModel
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

    public class ResultDataModel
    {
        public int Id { get; set; }
        public int WorkflowDesignId { get; set; }
        public string Starter { get; set; }
        public string CurrentStateName { get; set; }
        public int Status { get; set; }
        public string StartTimestamp { get; set; }
        public ResponseData Data { get; set; }
        public DesignDataModel DesignData { get; set; }
        public ITransactionData TransactionData { get; set; }
        public string RowVersion { get; set; }

        public static ResultDataModel Create(ResponseModelSuccess responseModel, string transactionTypeCode)
        {
            if (responseModel == null || responseModel.Instance == null)
            {
                return null;
            }

            ITransactionData transactionData = new TransferMoneyTransactionData();
            ResponseData responseData = new ResponseData();
            bool displaytransactionData = false;
            switch (transactionTypeCode)
            {
                case "1":
                    if (string.IsNullOrEmpty(responseModel.Instance.ResultData?.TransactionNumber) && string.IsNullOrEmpty(responseModel.Instance.ResultData?.DocNumber))
                    {
                        displaytransactionData = true;
                    }
                    else
                    {
                        transactionData = new TransferMoneyTransactionData
                        {
                            TransactionNumber = responseModel.Instance.ResultData?.TransactionNumber,
                            DocNumber = responseModel.Instance.ResultData?.DocNumber
                        };
                    }
                    responseData = new TransferMoneyResponseData
                    {
                        SourceDeposit = responseModel.Instance.Data?.SourceDeposit,
                        DestinationDeposit = responseModel.Instance.Data?.DestinationDeposit,
                        Amount = responseModel.Instance.Data?.Amount,
                        SourceComment = responseModel.Instance.Data?.SourceComment,
                        DestinationComment = responseModel.Instance.Data?.DestinationComment,
                        PaymentId = responseModel.Instance.Data?.PaymentId
                    };
                    break;
                case "2":
                    if (string.IsNullOrEmpty(responseModel.Instance.ResultData?.ReferenceNumber))
                    {
                        displaytransactionData = true;
                    }
                    else
                    {
                        transactionData = new PayaSatnaTransactionData
                        {
                            ReferenceNumber = responseModel.Instance.ResultData?.ReferenceNumber,
                        };
                    }
                    responseData = new PayaResponseData
                    {
                        SourceDeposit = responseModel.Instance.Data?.SourceDeposit,
                        DestinationDeposit = responseModel.Instance.Data?.DestinationIban,
                        Amount = responseModel.Instance.Data?.Amount,
                        SourceComment = responseModel.Instance.Data?.SourceComment,
                        DestinationComment = responseModel.Instance.Data?.DestinationComment,
                        PaymentId = responseModel.Instance.Data?.PaymentId,
                        DestinationFirstName = responseModel.Instance.Data?.DestinationFirstName,
                        DestinationLastName = responseModel.Instance.Data?.DestinationLastName,
                        CentralBankTransferDetailType = responseModel.Instance.Data?.CentralBankTransferDetailType
                    };
                    break;
                case "3":

                    if (string.IsNullOrEmpty(responseModel.Instance.ResultData?.ReferenceNumber))
                    {
                        displaytransactionData = true;
                    }
                    else
                    {
                        transactionData = new PayaSatnaTransactionData
                        {
                            ReferenceNumber = responseModel.Instance.ResultData?.ReferenceNumber,
                        };
                    }
                    responseData = new SatnaResponseData
                    {
                        SourceDeposit = responseModel.Instance.Data?.SourceDeposit,
                        DestinationDeposit = responseModel.Instance.Data?.DestinationIban,
                        Amount = responseModel.Instance.Data?.Amount,
                        SourceComment = responseModel.Instance.Data?.Comment,
                        PaymentId = responseModel.Instance.Data?.InstructionId,
                        DestinationFirstName = responseModel.Instance.Data?.DestinationFirstName,
                        DestinationLastName = responseModel.Instance.Data?.DestinationLastName,
                        CentralBankTransferDetailType = responseModel.Instance.Data?.CentralBankTransferDetailType

                    };
                    break;

                case "4":
                    if (responseModel.Instance.ResultData?.Result == null || !responseModel.Instance.ResultData.Result.Any())
                    {
                        displaytransactionData = true;
                    }
                    else
                    {
                        transactionData = new BatchPayaTransactionData
                        {
                            TransactionDataResult = responseModel.Instance.ResultData.Result
                            .Select(r => new PayaTransactionData
                            {
                                BatchTransferId = r.BatchTransferId,
                                BatchNumber = r.BatchNumber,
                                TransactionCode = r.TransactionCode,
                                IsSuccess = r.IsSuccess,
                                Message = r.Message,
                                PayaDetail = new PayaDetailModel
                                {
                                    Comment = r.PayaDetail?.Comment,
                                    PaymentId = r.PayaDetail?.PaymentId,
                                    BankName = r.PayaDetail?.BankName,
                                    IbanNumber = r.PayaDetail?.ShebaNumber,
                                    FirstName = r.PayaDetail?.FirstName,
                                    LastName = r.PayaDetail?.LastName,
                                    FullName = r.PayaDetail?.FullName,
                                    TrxAmount = r.PayaDetail?.Amount,
                                    RowId = r.PayaDetail?.RowId
                                }
                            }).ToList()
                        };
                    }

                    responseData = new BatchPayaResponseData
                    {
                        SourceDeposit = responseModel.Instance.Data?.SourceDeposit,
                        Amount = responseModel.Instance.Data?.TotalAmount,
                        SourceComment = responseModel.Instance.Data?.SourceComment,
                        DestinationComment = responseModel.Instance.Data?.Comment,
                        CentralBankTransferDetailType = responseModel.Instance.Data?.CentralBankTransferDetailType,
                        BatchPayaInfos = responseModel.Instance.Data?.BatchPayaInfos
                        .Select(batchPayaInfo => new BatchPayaInfoModel
                        {
                            Comment = batchPayaInfo.Comment,
                            PaymentId = batchPayaInfo.PaymentId,
                            BankName = batchPayaInfo.BankName,
                            IbanNumber = batchPayaInfo.ShebaNumber,
                            FirstName = batchPayaInfo.FirstName,
                            LastName = batchPayaInfo.LastName,
                            TrxAmount = batchPayaInfo.Amount,
                            RowId = batchPayaInfo.RowId
                        })
                        .ToList(),
                        TransactionId = responseModel.Instance.Data?.FileUniqueIdentifier
                    };
                    break;
            }

            return new ResultDataModel()
            {
                Id = responseModel.Instance.Id,
                WorkflowDesignId = responseModel.Instance.WorkflowDesignId,
                Starter = responseModel.Instance.Starter,
                CurrentStateName = responseModel.Instance.CurrentStateName,
                Status = responseModel.Instance.Status,
                StartTimestamp = !string.IsNullOrEmpty(responseModel.Instance.StartTimestamp) ?
                    DateTime.Parse(responseModel.Instance.StartTimestamp).GetShamsiDateString().AddSlashToDateString() + " " + DateTime.Parse(responseModel.Instance.StartTimestamp).ToString("HH:mm:ss") : null,
                Data = responseData,
                DesignData = new DesignDataModel
                {
                    DepositNumber = responseModel.Instance.DesignData?.DepositNumber
                },
                TransactionData = displaytransactionData ? null : transactionData,
                RowVersion = responseModel.Instance.RowVersion,
            };
        }

        public static List<ErrorItem> GenerateErrorListItem(ResponseModelFailed responseModelFailed)
        {
            if (responseModelFailed == null || responseModelFailed.Validations == null)
            {
                return null;
            }

            var errorList = new List<ErrorItem>();
            foreach (var validation in responseModelFailed.Validations)
            {
                foreach (var item in validation.Value)
                {
                    var paramName = validation.Key?.Split('.').ToList();
                    string newParamPath;
                    if (paramName.FirstOrDefault().ToLower().Equals("input", System.StringComparison.InvariantCultureIgnoreCase))
                    {
                        paramName.RemoveAt(0);
                        newParamPath = string.Join(".", paramName);
                    }
                    else
                        newParamPath = validation.Key;

                    errorList.Add(new ErrorItem { Code = 1038, Desc = item, ParamPath = newParamPath, ParamName = paramName.LastOrDefault() });
                }
            }
            return errorList;
        }
    }
}