using System;
using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Shaparak.SatnaTransferRequest.Start.Models.SubModels
{
    public class SatnaTransactionData : SatnaTransaction
    {
        public static SatnaTransactionData Create(InputRequest inputRequest, List<Error> errorList, DateTime? activationTime, string transferMoneyBillNumber, DateTime? registrationDate)
        {
            return new SatnaTransactionData
            {
                TransactionId = inputRequest.TransactionId,
                SourceDepositNumber = inputRequest.SourceIban,
                Amount = inputRequest.Amount,
                NationalCode = inputRequest.OwnerNationalId,
                FullName = inputRequest.OwnerName,
                DestinationIBAN = inputRequest.DestinationIban,                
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
