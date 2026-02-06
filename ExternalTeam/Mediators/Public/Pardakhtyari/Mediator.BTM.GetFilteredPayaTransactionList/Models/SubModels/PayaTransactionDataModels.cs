using System;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.BTM.GetFilteredPayaTransactionList.Models.SubModels
{
    public class PayaTransactionResponse : PayaTransaction
    {
        public DateTime InsertDate { get; set; }

        public DateTime? BaseDateTime { get; set; }        
    }

    public class PayaTransactionResult : PayaTransaction
    {
        public DateTime InsertDate { get; set; }

        public DateTime? BaseDateTime { get; set; }        

        public static PayaTransactionResult Create(PayaTransactionResponse response)
        {
            if (response is null)
                return null;
            return new PayaTransactionResult
            {
                AccountType = response.AccountType,
                ActivationDateTime = response.ActivationDateTime,
                Amount = response.Amount,
                Branch = response.Branch,
                CustomerNumber = response.CustomerNumber,
                DataKind = response.DataKind,
                DepositIBAN = response.DepositIBAN,
                Description = response.Description,
                DestAccount = response.DestAccount,
                DestinationIBAN = response.DestinationIBAN,
                EndPointAddress = response.EndPointAddress,
                EndToEndId = response.EndToEndId,
                Error = response.Error,
                ErrorCode = response.ErrorCode,
                FullName = response.FullName,
                Id = response.Id,
                InsertDate = response.InsertDate,
                IsAutoVerify = response.IsAutoVerify,
                IsDirectVerify = response.IsDirectVerify,
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                MetaData = response.MetaData,
                NationalCode = response.NationalCode,
                RequestTransactionId = response.RequestTransactionId,
                ShaparakReferenceNumber = response.ShaparakReferenceNumber,
                ShaparakTrackingNumber = response.ShaparakTrackingNumber,
                SourceDepositNumber = response.SourceDepositNumber,
                SpecialNumber = response.SpecialNumber,
                Status = response.Status,
                TransactionCode = response.TransactionCode,
                TransactionId = response.TransactionId,
                TransferMoneyBillNumber = response.TransferMoneyBillNumber,
                BaseDateTime= response.BaseDateTime,
                RegistrationDate = response.RegistrationDate
            };
        }
    }
}
