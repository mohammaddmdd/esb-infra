using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Mediator.In.Core.BatchTransferSatna.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public List<C2CReturn> Result { get; set; }

        public static ResultDataModel Create(RegisterGroupC2CMessageServiceVO response)
        {
            if (response == null)
            {
                return null;
            }
            return new ResultDataModel()
            {
                TransactionCode = response.TransactionCode,
                TransactionDate = response.ResponseDateTime,
                Result = response.C2CReturnVOS?.C2CReturnVO?.Select(item => new C2CReturn
                {
                    SenderReturnDepositNumber = item.SenderReturnDepositNumber,
                    SenderCustomerNumber = item.SenderCustomerNumber,
                    SenderName = item.SenderName,
                    SenderLastName = item.SenderLastName,
                    SenderNationalCode = item.SenderNationalCode,
                    Amount = item.Cost,
                    Currency = new CurrencyModel() 
                    { 
                        CurrencyId = item.Currency?.Id,
                        CurrencyName = item.Currency?.Name 
                    },
                    RecieverName = item.RecieverName,
                    RecieverLastName = item.RecieverLastName,
                    DestBranchName = item.DestBranchName,
                    RecieverDepositNumber = item.RecieverDepositNumber,
                    UserReferenceNumber = item.UserReferenceNumber,
                    CreationTime = item.CreationTime,
                    CreationDate = item.CreationDate,
                    StatusCode = item.StatusCode,
                    StatusValue = item.StatusValue,
                    TransactionChannelType = item.TransactionChannelType,
                    Description = item.Description,
                    SenderDepositNumber = item.SenderDepositNumber,
                    InstructionId = item.InstructionId,
                    Detail = item.Detail,
                    DetailType = item.DetailType,
                    SenderShahabCode = item.SenderShahabCode,
                    SenderPostalCode = item.SenderPostalCode,
                    DestBankName = item.DestBankName,
                    RegistrantCustomerNumber = item.RegistrantCustomerNumber,
                    FileUniqueIdentifier = item.FileUniqueIdentifier
                }).ToList()
            };
        }
    }

    public class C2CReturn
    {
        public string SenderReturnDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderName { get; set; }
        public string SenderLastName { get; set; }
        public string SenderNationalCode { get; set; }
        public string Amount { get; set; }
        public CurrencyModel Currency { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string Description { get; set; }
        public string SenderDepositNumber { get; set; }
        public string InstructionId { get; set; }
        public string Detail { get; set; }
        public string DetailType { get; set; }
        public string SenderShahabCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CommissionDepositNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CommissionAmount { get; set; }
        public string SenderPostalCode { get; set; }
        public string DestBankName { get; set; }
        public string RegistrantCustomerNumber { get; set; }
        public string FileUniqueIdentifier { get; set; }
    }

    public class CurrencyModel
    {
        public string CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        
    }
}


