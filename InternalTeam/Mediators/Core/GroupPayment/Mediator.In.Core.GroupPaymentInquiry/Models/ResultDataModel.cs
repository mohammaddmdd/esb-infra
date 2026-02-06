using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;

namespace Mediator.In.Core.GroupPaymentInquiry.Models
{
    public class ResultDataModel  
    {
        public string TransactionStatus { get; set; }
        public List<ErrorItem> RecordErrorsList { get; set; }
        public Result Result { get; set; }
        public static ResultDataModel Create(ResponseModel response, InquiryTransactionResultDataModel inquiryTransactionResult)
        {
            if (response == null)
            {
                return null;
            }
            List<ProgressState> stateList = new List<ProgressState> {ProgressState.Init,ProgressState.Downloaded,ProgressState.Loaded,ProgressState.InfoInserted};
            string transactionStatus = string.Empty;

            if (inquiryTransactionResult.TransactionStatus == TransactionState.Failed)
                transactionStatus = Enum.GetName(typeof(TransactionState), inquiryTransactionResult.TransactionStatus);
            else
            {
                if (stateList.Contains(inquiryTransactionResult.ProgressState))
                    transactionStatus = "Processing";
                else
                    transactionStatus = Enum.GetName(typeof(ProgressState), inquiryTransactionResult.ProgressState);
            }
            return new ResultDataModel
            {
                TransactionStatus = transactionStatus,
                RecordErrorsList = inquiryTransactionResult.RecordErrorsList != null? inquiryTransactionResult.RecordErrorsList.JsonDeserialize<List<ErrorItem>>() : null,
                Result = new Result
                {
                    TransactionId = response.FileName,
                    DateTime =  DateTime.Parse(inquiryTransactionResult.DateTime).GetShamsiDateString().AddSlashToDateString(),
                    CustomerNumber = inquiryTransactionResult.CustomerNumber,
                    State = response.State,
                    LineCount = response.LineCount,
                    TotalInternalAmount = string.IsNullOrEmpty(response.TotalInternalAmount)? "0" : response.TotalInternalAmount,
                    TotalPayaAmount= string.IsNullOrEmpty(response.TotalACHAmount) ? "0" : response.TotalACHAmount,
                    TotalSatnaAmount= string.IsNullOrEmpty( response.TotalSatnaAmount) ? "0" : response.TotalSatnaAmount,
                    TotalAmount = string.IsNullOrEmpty(response.TotalAmount) ? "0" : response.TotalAmount,
                    TotalCommissionPayaAmount = string.IsNullOrEmpty(response.TotalCommissionACHAmount) ? "0" : response.TotalCommissionACHAmount,
                    TotalCommissionSatnaAmount = string.IsNullOrEmpty( response.TotalCommissionSatnaAmount) ? "0" : response.TotalCommissionSatnaAmount,
                    TotalCommissionInternalAmount = string.IsNullOrEmpty(response.TotalCommissionInternalAmount) ? "0" : response.TotalCommissionInternalAmount,
                    CountPaya = string.IsNullOrEmpty(response.CountACH) ? "0" : response.CountACH,
                    InternalRecordCount = string.IsNullOrEmpty( response.InternalRecordCount) ? "0" : response.InternalRecordCount,
                    RefundDeposit = string.IsNullOrEmpty(inquiryTransactionResult.RefundDeposit) ? "0" : inquiryTransactionResult.RefundDeposit,
                    SourceDeposit = string.IsNullOrEmpty(inquiryTransactionResult.SourceDeposit) ? "0" : inquiryTransactionResult.SourceDeposit,
                    SourceDepositCommission = string.IsNullOrEmpty(inquiryTransactionResult.SourceDepositCommission) ? "0" : inquiryTransactionResult.SourceDepositCommission,
                    ThresholdAmount = inquiryTransactionResult.ThresholdAmount 
                }
            };
        }
    }
    public class Result
    {
        public string TransactionId { get; set; }
        public string DateTime { get; set; }
        public string CustomerNumber { get; set; }
        public string State { get; set; }
        public string LineCount { get; set; }
        public string TotalAmount { get; set; }
        public string TotalInternalAmount { get; set; }
        public string TotalPayaAmount { get; set; }
        public string TotalSatnaAmount { get; set; }
        public string TotalCommissionPayaAmount { get; set; }
        public string TotalCommissionSatnaAmount { get; set; }
        public string TotalCommissionInternalAmount { get; set; }
        public string CountPaya { get; set; }
        public string InternalRecordCount { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string SourceDepositCommission { get; set; }
        public long? ThresholdAmount { get; set; }

    }
}