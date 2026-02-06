using System;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Shaparak.PayaTransferRequest.Start.Models.SubModels
{
    public class PayaTransactionData : PayaTransaction
    {
        public static PayaTransactionData Create(InputRequest inputRequest, List<Error> errorList, DateTime? activationTime, string transferMoneyBillNumber,DateTime? registrationDate)
        {
            return new PayaTransactionData
            {
                TransactionId = inputRequest.TransactionId,
                SourceDepositNumber = inputRequest.SourceIban,
                Amount = inputRequest.Amount,
                NationalCode = inputRequest.OwnerNationalId,
                FullName = inputRequest.OwnerName,
                DestinationIBAN = inputRequest.DestinationIban,
                TransferMoneyBillNumber = transferMoneyBillNumber,
                IsAutoVerify = !errorList.Any(),
                Error = errorList.Any() ? errorList.ToSafeJson() : string.Empty,
                ShaparakTrackingNumber = inputRequest.TrackingNumber,
                ShaparakReferenceNumber = inputRequest.ReferenceNumber,
                ActivationDateTime = activationTime,
                Status = errorList.Any() ? 3 : 0,
                Description = inputRequest.Description,
                RegistrationDate = registrationDate
            };
        }

    }
}
