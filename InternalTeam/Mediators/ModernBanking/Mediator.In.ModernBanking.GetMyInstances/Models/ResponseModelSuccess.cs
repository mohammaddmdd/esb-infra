using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.GetMyInstances.Models
{
    public class ResponseModelSuccess
    {
        [JsonProperty("instances")]
        public Instances Instances { get; set; }
        [JsonProperty("userData")]
        public List<UserDataResponse> UserData { get; set; }

    }
    public class Instances
    {
        [JsonProperty("results")]
        public List<ResultsResponse> Results { get; set; }
        [JsonProperty("pageSize")]
        public int PageSize { get; set; }
        [JsonProperty("pageNumber")]
        public int PageNumber { get; set; }
        [JsonProperty("total")]
        public int Total { get; set; }
    }
    public class UserDataResponse
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }

    public class ResultResponse
    {
        [JsonProperty("batchTransferId")]
        public int BatchTransferId { get; set; }

        [JsonProperty("batchNumber")]
        public int BatchNumber { get; set; }

        [JsonProperty("payaDetail")]
        public PayaDetailResponse PayaDetail { get; set; }

        [JsonProperty("transactionCode")]
        public string TransactionCode { get; set; }

        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class ResultsResponse
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("workflowDesignId")]
        public int WorkflowDesignId { get; set; }

        [JsonProperty("starter")]
        public string Starter { get; set; }

        [JsonProperty("currentStateName")]
        public string CurrentStateName { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("startTimestamp")]
        public string StartTimestamp { get; set; }

        [JsonProperty("designData")]
        public DesignDataResponse DesignData { get; set; }

        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("resultData")]
        public ResultDataResponse ResultData { get; set; }

        [JsonProperty("rowVersion")]
        public string RowVersion { get; set; }
    }
    public class Data
    {
        [JsonProperty("sourceDeposit")]
        public string SourceDeposit { get; set; }

        [JsonProperty("destinationDeposit")]
        public string DestinationDeposit { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("sourceComment")]
        public string SourceComment { get; set; }

        [JsonProperty("destinationComment")]
        public string DestinationComment { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("destinationIban")]
        public string DestinationIban { get; set; }

        [JsonProperty("destinationFirstName")]
        public string DestinationFirstName { get; set; }

        [JsonProperty("destinationLastName")]
        public string DestinationLastName { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("instructionId")]
        public string InstructionId { get; set; }

        [JsonProperty("centralBankTransferDetailType")]
        public int CentralBankTransferDetailType { get; set; }

        [JsonProperty("totalAmount")]
        public double TotalAmount { get; set; }

        [JsonProperty("batchPayaInfos")]
        public List<BatchPayaInfo> BatchPayaInfos { get; set; }

        [JsonProperty("fileUniqueIdentifier")]
        public string FileUniqueIdentifier { get; set; }
    }
    public class DesignDataResponse
    {
        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }
    }
    public class ResultDataResponse
    {

        [JsonProperty("Result")]
        public List<ResultResponse> PayaDetails { get; set; }

        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        [JsonProperty("transactionNumber")]
        public string TransactionNumber { get; set; }

        [JsonProperty("docNumber")]
        public string DocNumber { get; set; }
    }

    public class BatchPayaInfo
    {
        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("isRecordValid")]
        public bool IsRecordValid { get; set; }

        [JsonProperty("rowId")]
        public string RowId { get; set; }

        [JsonProperty("IbanOwnerName")]
        public string IbanOwnerName { get; set; }

        [JsonProperty("ibanStatusName")]
        public string IbanStatusName { get; set; }

        [JsonProperty("ibanStatusCode")]
        public string IbanStatusCode { get; set; }
    }

    public class PayaDetailResponse
    {
        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        [JsonProperty("lastName")]
        public string LastName { get; set; }

        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("amountText")]
        public string AmountText { get; set; }

        [JsonProperty("isRecordValid")]
        public string IsRecordValid { get; set; }

        [JsonProperty("rowId")]
        public string RowId { get; set; }

        [JsonProperty("IbanOwnerName")]
        public string IbanOwnerName { get; set; }

        [JsonProperty("ibanStatusName")]
        public string IbanStatusName { get; set; }

        [JsonProperty("ibanStatusCode")]
        public string IbanStatusCode { get; set; }
    }
}
