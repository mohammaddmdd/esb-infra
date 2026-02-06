using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Mediator.In.ModernBanking.StartInstance.Models
{
    public class ResultDataModel
    {
        public int InstanceId { get; set; }
        public InstanceModel Instance { get; set; }

        public static ResultDataModel Create(ResponseModelSuccess response, string transactionTypeCode)
        {
            if (response == null)
            {
                return null;
            }
            TransactionDataModel transactionData = new TransactionDataModel();
            DataDetail data = new DataDetail();
            switch (transactionTypeCode)
            {
                case "1":
                    transactionData = response.Instance?.ResultData == null ? null : new TransferMoneyResponseData()
                    {
                        TransactionNumber = response.Instance?.ResultData?.TransactionNumber,
                        DocNumber = response.Instance?.ResultData?.DocNumber,
                    };
                    data = response.Instance?.Data == null ? null : new TransferMoneyDetail
                    {
                        SourceDeposit = response.Instance?.Data?.SourceDeposit,
                        DestinationDeposit = response.Instance?.Data?.DestinationDeposit,
                        Amount = response.Instance?.Data?.Amount,
                        SourceComment = response.Instance?.Data?.SourceComment,
                        DestinationComment = response.Instance?.Data?.DestinationComment,
                        PaymentId = response.Instance?.Data?.PaymentId,
                    };
                    break;
                case "2":
                    transactionData = response.Instance?.ResultData == null ? null : new PayaSatnaResponseData()
                    {
                        ReferenceNumber = response.Instance?.ResultData?.ReferenceNumber
                    };
                    data = response.Instance?.Data == null ? null : new PayaData
                    {
                        SourceDeposit = response.Instance?.Data?.SourceDeposit,
                        DestinationDeposit = response.Instance?.Data?.DestinationIban,
                        Amount = response.Instance?.Data?.Amount,
                        SourceComment = response.Instance?.Data?.SourceComment,
                        DestinationComment = response.Instance?.Data?.DestinationComment,
                        PaymentId = response.Instance?.Data?.PaymentId,
                        DestinationFirstName = response.Instance?.Data?.DestinationFirstName,
                        DestinationLastName = response.Instance?.Data?.DestinationLastName,
                        CentralBankTransferDetailType = response.Instance?.Data?.CentralBankTransferDetailType,
                    };
                    break;
                case "3":
                    transactionData = response.Instance?.ResultData == null ? null : new PayaSatnaResponseData()
                    {
                        ReferenceNumber = response.Instance?.ResultData?.ReferenceNumber
                    };
                    data = response.Instance?.Data == null ? null : new SatnaDetail
                    {
                        SourceDeposit = response.Instance?.Data?.SourceDeposit,
                        DestinationDeposit = response.Instance?.Data?.DestinationIban,
                        Amount = response.Instance?.Data?.Amount,
                        SourceComment = response.Instance?.Data?.Comment,
                        PaymentId = response.Instance?.Data?.InstructionId,
                        DestinationFirstName = response.Instance?.Data?.DestinationFirstName,
                        DestinationLastName = response.Instance?.Data?.DestinationLastName,
                        CentralBankTransferDetailType = response.Instance?.Data?.CentralBankTransferDetailType,
                    };
                    break;
                case "4":
                    transactionData = response.Instance?.ResultData == null ? null : new BatchPayaResponseData()
                    {
                        TransactionDataResult = response.Instance?.ResultData?.Result
                        ?.Select(x => new TransactionDataResultModel
                        {
                            BatchTransferId = x.BatchTransferId,
                            BatchNumber = x.BatchNumber,
                            TransactionCode = x.TransactionCode,
                            IsSuccess = x.IsSuccess,
                            Message = x.Message,
                            PayaDetail = new PayaDetailModel
                            {
                                Comment = x.PayaDetail?.Comment,
                                PaymentId = x.PayaDetail?.PaymentId,
                                BankName = x.PayaDetail?.BankName,
                                IbanNumber = x.PayaDetail?.ShebaNumber,
                                FirstName = x.PayaDetail?.FirstName,
                                LastName = x.PayaDetail?.LastName,
                                FullName = x.PayaDetail?.FullName,
                                TrxAmount = x.PayaDetail?.Amount,
                                RowId = x.PayaDetail?.RowId,
                            },

                        }).ToList()
                    };
                    data = response.Instance?.Data == null ? null : new BatchPayaDetail
                    {
                        SourceDeposit = response.Instance?.Data?.SourceDeposit,
                        Amount = response.Instance?.Data?.TotalAmount,
                        SourceComment = response.Instance?.Data?.SourceComment,
                        DestinationComment = response.Instance?.Data?.Comment,
                        CentralBankTransferDetailType = response.Instance?.Data?.CentralBankTransferDetailType,
                        TransactionId = response.Instance?.Data?.FileUniqueIdentifier,
                        BatchPayaInfos = response.Instance?.Data?.BatchPayaInfos?.Select(x => new BatchPayaInfoModel
                        {
                            Comment = x.Comment,
                            PaymentId = x.PaymentId,
                            BankName = x.BankName,
                            IbanNumber = x.ShebaNumber,
                            FirstName = x.FirstName,
                            LastName = x.LastName,
                            TrxAmount = x.Amount,
                            RowId = x.RowId,
                        }).ToList(),
                    };
                    break;
            }
            return new ResultDataModel
            {
                InstanceId = response.InstanceId,
                Instance = new InstanceModel
                {
                    Id = response.Instance?.Id,
                    WorkflowDesignId = response.Instance?.WorkflowDesignId,
                    Starter = response.Instance?.Starter,
                    CurrentStateName = response.Instance?.CurrentStateName,
                    Status = response.Instance?.Status,
                    StartTimestamp = !string.IsNullOrEmpty(response.Instance?.StartTimestamp) ?
                        new PersianDateTimeHelper(DateTime.Parse(response.Instance?.StartTimestamp)).ToString("yyyy/MM/dd HH:mm:ss") : null,
                    RowVersion = response.Instance?.RowVersion,
                    DesignData = new DesignDataModel
                    {
                        DepositNumber = response.Instance?.DesignData?.DepositNumber
                    },
                    Data = data,
                    TransactionData = transactionData,
                }
            };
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
                        if (pName[2].ToLower() == "CentralBankTransferDetailType".ToLower())
                        {
                            pName[2] = "CentralBankTransferDetailType";
                        }
                        else if (pName[2].ToLower() == "DestinationIban".ToLower())
                        {
                            pName[2] = "DestinationDeposit";
                        }
                        else if (pName[2].ToLower() == "FileUniqueIdentifier".ToLower())
                        {
                            pName[2] = "TransactionId";
                        }
                        else if (pName[2].ToLower() == "TotalAmount".ToLower())
                        {
                            pName[2] = "Amount";
                        }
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
    public class InstanceModel
    {
        public int? Id { get; set; }
        public int? WorkflowDesignId { get; set; }
        public string Starter { get; set; }
        public string CurrentStateName { get; set; }
        public int? Status { get; set; }
        public string StartTimestamp { get; set; }
        public DesignDataModel DesignData { get; set; }
        public DataDetail Data { get; set; }
        public TransactionDataModel TransactionData { get; set; }
        public string RowVersion { get; set; }
    }
    public class TransactionDataResultModel
    {
        public int BatchTransferId { get; set; }
        public int BatchNumber { get; set; }
        public PayaDetailModel PayaDetail { get; set; }
        public string TransactionCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }
    public class PayaDetailModel : BatchPayaInfoModel
    {
        public string FullName { get; set; }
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
        public int? RowId { get; set; }
    }
    public class DataDetail
    {
        public string SourceDeposit { get; set; }
        public string Amount { get; set; }
        public string SourceComment { get; set; }
    }
    public class TransferMoneyDetail : DataDetail
    {
        public string DestinationComment { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }
    public class PayaData : DataDetail
    {
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string DestinationComment { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }
    public class SatnaDetail : DataDetail
    {
        public string DestinationFirstName { get; set; }
        public string DestinationLastName { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string DestinationDeposit { get; set; }
        public string PaymentId { get; set; }
    }
    public class BatchPayaDetail : DataDetail
    {
        public List<BatchPayaInfoModel> BatchPayaInfos { get; set; }
        public int? CentralBankTransferDetailType { get; set; }
        public string TransactionId { get; set; }
        public string DestinationComment { get; set; }
    }
    public class DesignDataModel
    {
        public string DepositNumber { get; set; }
    }
    public class TransactionDataModel
    {
    }
    public class TransferMoneyResponseData : TransactionDataModel
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }
    }
    public class BatchPayaResponseData : TransactionDataModel
    {
        public List<TransactionDataResultModel> TransactionDataResult { get; set; }
    }
    public class PayaSatnaResponseData : TransactionDataModel
    {
        public string ReferenceNumber { get; set; }
    }
}