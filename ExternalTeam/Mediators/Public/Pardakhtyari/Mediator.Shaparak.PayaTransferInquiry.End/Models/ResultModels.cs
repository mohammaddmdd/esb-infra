using Mediator.Shaparak.PayaTransferInquiry.End.Models.SubModels;
using Mediator.Shaparak.PayaTransferInquiry.End.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Shaparak.PayaTransferInquiry.End.Models
{
    public class Result
    {
        [JsonProperty("sourceIban")]
        public string SourceIban { get; set; }

        [JsonProperty("transferType")]
        public int? TransferType { get; set; }

        [JsonProperty("transactionDate")]
        public long? TransactionDate { get; set; }

        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("destinationIban")]
        public string DestinationIban { get; set; }

        [JsonProperty("ownerName")]
        public string OwnerName { get; set; }

        [JsonProperty("ownerNationalId")]
        public string OwnerNationalId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("externalTransactionId")]
        public string ExternalTransactionId { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public long? RegistrationDate { get; set; }

        [JsonProperty("lastUpdate")]
        public long? LastUpdate { get; set; }

        [JsonProperty("errors")]
        public List<ErrorResult> Errors { get; set; }

        internal static Result CreateWithPayaDetailsResponse(SearchPayaDetailsResultData resultData)
        {
            return new Result
            {
                TransferType = 0,
                Amount = resultData.Amount,
                SourceIban = resultData.SourceIban,
                DestinationIban = resultData.DestinationIban,
                TransactionDate = CommonHelper.ConvertShamsiDateTimeToTimeStampInMillisecond(resultData.TransactionDateTime),
                RegistrationDate = CommonHelper.ConvertShamsiDateTimeToTimeStampInMillisecond(resultData.TransactionDateTime),
                TransactionId = resultData.TransactionNumber,
                TrackingNumber = string.Empty,
                ReferenceNumber = string.Empty,
                OwnerNationalId = string.Empty,
                Errors = null,
                OwnerName = resultData.AccountName,
                ExternalTransactionId = string.Empty,
                Description = resultData.SourceComment,
                LastUpdate = CommonHelper.ConvertShamsiDateTimeToTimeStampInMillisecond(resultData.TransactionDateTime),
                Status = CommonHelper.MapStatusForeign(resultData.ForeignState)
            };
        }
      
        internal static Result CreateWithPayaTransferAndBtmResponse(SearchPayaDetailsResultData payaDetailsResponse, BtmPayaInquiryResponse btmResponse)
        {
            return new Result
            {
                TransferType = 0,
                Amount = btmResponse.Amount,
                SourceIban = btmResponse.SourceDepositNumber,
                DestinationIban = btmResponse.DestinationIBAN,
                TransactionDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.ActivationDateTime),
                RegistrationDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.RegistrationDate),
                TransactionId = btmResponse.EndToEndId,
                TrackingNumber = btmResponse.ShaparakTrackingNumber,
                ReferenceNumber = btmResponse.ShaparakReferenceNumber,
                OwnerNationalId = btmResponse.NationalCode,
                Errors = !string.IsNullOrWhiteSpace(btmResponse.Error) ? btmResponse.Error.JsonDeserialize<List<ErrorResult>>() : null,
                OwnerName = btmResponse.FullName,
                ExternalTransactionId = btmResponse.TransactionId,
                Description = btmResponse.Description,                
                LastUpdate = CommonHelper.ConvertShamsiDateTimeToTimeStampInMillisecond(payaDetailsResponse.TransactionDateTime),
                Status = CommonHelper.MapStatusForeign(payaDetailsResponse.ForeignState)
            };
        }

        internal static Result CreateWithBtmResponse(BtmPayaInquiryResponse btmResponse)
        {
            return new Result
            {
                TransferType = 0,
                Amount = btmResponse.Amount,
                SourceIban = btmResponse.SourceDepositNumber,
                DestinationIban = btmResponse.DestinationIBAN,
                TransactionDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.ActivationDateTime),
                RegistrationDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.RegistrationDate),
                TransactionId = btmResponse.EndToEndId,
                TrackingNumber = btmResponse.ShaparakTrackingNumber,
                ReferenceNumber = btmResponse.ShaparakReferenceNumber,
                OwnerNationalId = btmResponse.NationalCode,
                Errors = !string.IsNullOrWhiteSpace(btmResponse.Error) ? btmResponse.Error.JsonDeserialize<List<ErrorResult>>() : null,
                OwnerName = btmResponse.FullName,
                ExternalTransactionId = btmResponse.TransactionId,
                Description = btmResponse.Description,
                Status = btmResponse.Status
            };
        }

        internal static Result CreateByUnsuccessPayaTransaction(BtmPayaInquiryResponse btmResponse)
        {
            return new Result
            {
                TransferType = 0,
                Amount = btmResponse.Amount,
                SourceIban = btmResponse.SourceDepositNumber,
                DestinationIban = btmResponse.DestinationIBAN,
                TransactionDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.ActivationDateTime),
                RegistrationDate = CommonHelper.ConvertToTotalMillisecond(btmResponse.RegistrationDate),
                TransactionId = btmResponse.EndToEndId,
                TrackingNumber = btmResponse.ShaparakTrackingNumber,
                ReferenceNumber = btmResponse.ShaparakReferenceNumber,
                OwnerNationalId = btmResponse.NationalCode,
                Errors = !string.IsNullOrWhiteSpace(btmResponse.Error) ? btmResponse.Error.JsonDeserialize<List<ErrorResult>>() : null,
                OwnerName = btmResponse.FullName,
                ExternalTransactionId = btmResponse.TransactionId,
                Description = btmResponse.Description,
                LastUpdate = CommonHelper.ConvertToTotalMillisecond(btmResponse.InsertDate),
                Status = btmResponse.Status
            };
        }
    }
}
