using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.SatnaTransferRequest.Start.Helpers;

namespace Mediator.Shaparak.SatnaTransferRequest.Start.Models
{
    public class OutputRequest
    {
        public long Amount { get; set; }

        public string DestionationDepNum { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastname { get; set; }

        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }        

        public string DetailType { get; set; }

        public string TransactionId { get; set; }

        public bool IsAutoVerify { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public string TrackingNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string skipCharRegex, string descriptionOption, string detailType, bool isAutoVerify, DateTime? registrationDate)
        {
            var trxDate = inputRequest.TransactionDate?.TimeStampToLocalTime();

            string pTrxDate;
            if (trxDate != null)
                pTrxDate = new PersianDateTimeHelper(trxDate).ToString("yyyy/MM/dd HH:mm:ss.fff");
            else
                pTrxDate = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd HH:mm:ss.fff");

            return new OutputRequest
            {
                TransactionId = inputRequest.TransactionId,
                Description = string.IsNullOrWhiteSpace(inputRequest.Description) ? descriptionOption : inputRequest.Description.RemoveSpecialChar(skipCharRegex),
                DestionationDepNum = inputRequest.DestinationIban,               
                RecieverName = inputRequest.OwnerName.RemoveSpecialChar(skipCharRegex),
                Amount = inputRequest.Amount.ToSafeLong(),
                TransactionDate = pTrxDate,
                SourceDepNum = inputRequest.SourceIban,
                DetailType = detailType,                
                IsAutoVerify = isAutoVerify,
                RegistrationDate = registrationDate,                
                RecieverLastname = inputRequest.OwnerName.RemoveSpecialChar(skipCharRegex), 
                ReferenceNumber = inputRequest.ReferenceNumber,
                TrackingNumber = inputRequest.TrackingNumber                                                              
            };                                
        }

    }
}
