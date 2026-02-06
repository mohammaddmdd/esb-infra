using System;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.PayaTransferRequest.Start.Helpers;
using Mediator.Shaparak.PayaTransferRequest.Start.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace Mediator.Shaparak.PayaTransferRequest.Start.Models
{
    public class OutputRequest
    {
        public string DestComment { get; set; }

        public string SrcComment { get; set; }

        public long Amount { get; set; }

        public string DestinationIban { get; set; }

        public string RecieverFullName { get; set; }

        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string NationalCode { get; set; }

        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }

        public string DetailType { get; set; }

        public bool IsAutoVerify { get; set; }

        public DateTime? RegistrationDate { get; set; }

        public List<SystemMetaData> SystemMetaData { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string skipCharRegex, string descriptionOption, string detailType, bool isAutoVerify, string trxTypeCode, string trxCauseTypeCode
, string srcToolTypeCode, string srcToolId, string destToolTypeCode, string destToolId, string trxChannel, DateTime? registrationDate)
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
                DestinationIban = inputRequest.DestinationIban,
                NationalCode = inputRequest.OwnerNationalId,
                RecieverFullName = inputRequest.OwnerName.RemoveSpecialChar(skipCharRegex),
                Amount = inputRequest.Amount.ToSafeLong(),
                TransactionDate = pTrxDate,
                SourceDepNum = inputRequest.SourceIban,
                DetailType = detailType,
                SrcComment = "^" + inputRequest.Description.RemoveSpecialChar(skipCharRegex) + "^" + inputRequest.ReferenceNumber + "^",
                DestComment = inputRequest.ReferenceNumber,
                IsAutoVerify = isAutoVerify,
                RegistrationDate = registrationDate,
                SystemMetaData = SubModels.SystemMetaData.Create(inputRequest.ReferenceNumber, trxTypeCode, trxCauseTypeCode, srcToolTypeCode, srcToolId, destToolTypeCode, destToolId, trxChannel)
            };
        }
    }
}
