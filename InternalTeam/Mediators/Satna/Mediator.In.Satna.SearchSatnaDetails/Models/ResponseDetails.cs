using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Satna.SearchSatnaDetails.Models
{
    public class ResponseDetails
    {
        public string SourceReturnDepositNumber { get; set; }
        public string SourceCustomerNumber { get; set; }
        public string SourceName { get; set; }
        public string SourceLastName { get; set; }
        public string Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestinationBankName { get; set; }
        public string DestinationBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CreationDate { get; set; }
        public string UserName { get; set; }
        public string SendDate { get; set; }
        public string SendTime { get; set; }
        public string StatusCode { get; set; }
        public string StatusValue { get; set; }
        public string TransactionChannelType { get; set; }
        public string SourceIban { get; set; }
        public string DueDate { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionNumber { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBankSwiftCode { get; set; }
        public string SenderDepositNumber { get; set; }

        public static List<ResponseDetails> Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return responseModel.ResultData.Select(item => new ResponseDetails
            {
                SourceReturnDepositNumber = "",//item.SourceReturnDepositNumber,
                SourceCustomerNumber = item.SourceCustomerNumber,
                SourceName = item.SourceFirstName,
                SourceLastName = item.SourceLastName,
                Amount = item.amount,
                RecieverName = item.DestinationFirstName,
                RecieverLastName = item.DestinationLastName,
                DestinationBankName = item.DestinationBankName,
                DestinationBranchName = "",
                RecieverDepositNumber = "",
                UserReferenceNumber = item.MessageReferenceNumber,
                ReferenceNumber = item.TransactionReferenceNumber,
                CreationTime = item.CreationTime,
                CreationDate = item.CreationTime,
                UserName = item.UserName,
                SendDate = "",//item.SendDate,
                SendTime = "",//item.SendTime,
                StatusCode = "",//  GetCore3Status(item.LastState),
                StatusValue = item.LastStateValue,
                TransactionChannelType = item.TransactionChannelType,
                SourceIban = item.SourceIban,
                DueDate = item.DueDate,
                DocumentNumber = item.DocumentNumber,
                TransactionNumber = item.TransactionCode,
                DestinationBankCode = item.DestinationBicCode,
                DestinationBankSwiftCode = item.DestinationBicCode,
                SenderDepositNumber ="",
            }).ToList();
        }

        private static string GetCore3Status(string satnaStatus)
        {
            if (!string.IsNullOrEmpty(satnaStatus) && StatusMapping3.TryGetValue(satnaStatus, out string value))
            {
                return value;
            }
            else
            {
                return satnaStatus;
            }
        }

        private static readonly Dictionary<string, string> StatusMapping3 = new Dictionary<string, string>
        {
            //{ "Satna", "Core3" },
            {"SATNA_REGISTERED_IN_BRANCH", "REGISTERED_IN_BRANCH"},
            {"SATNA_SENT_TO_CENTER", "SENT_TO_CENTER"},
            {"SATNA_REJECTED_IN_BRANCH", "REJECTED_IN_BRANCH" },
            {"SATNA_READY_TO_SEND_TO_CENTRAL_BANK", "READY_TO_SEND_TO_CENTRAL_BANK"},
            {"SATNA_REJECTED_IN_SATNA_BRANCH", "REJECTED_IN_SATNA_BRANCH"},
            {"SATNA_REJECTED_CASH_RETURNED", "REJECTED_CASH_RETURNED"},
            {"SATNA_SENT_TO_CENTER_AFTER_REJECTING_SEND", "SENT_TO_CENTER_AFTER_REJECTING_SEND"},
            {"SATNA_C2C_SENT_TO_CENTRAL_BANK", "C2C_SENT_TO_CENTRAL_BANK"},
            {"SATNA_C2C_RECIEVED_UNAMBIGUOUS", "C2C_RECIEVED_UNAMBIGUOUS"},
            {"SATNA_C2C_RECIEVED_AMBIGUOUS", "C2C_RECIEVED_AMBIGUOUS"},
            {"SATNA_C2C_RECIEVED_APPROVED", "C2C_RECIEVED_APPROVED"},
            {"SATNA_C2C_RECIEVED_REJECTED", "C2C_RECIEVED_REJECTED"},
            {"SATNA_C2C_REJECTED_IN_DEST_BANK", "C2C_REJECTED_IN_DEST_BANK"},
            {"SATNA_C2C_EXIST_IN_FILE", "C2C_EXIST_IN_FILE"},
            {"SATNA_C2C_PAYED_IN_FILE", "C2C_PAYED_IN_FILE"},
            {"SATNA_C2C_NOT_PAYED_IN_FILE", "C2C_NOT_PAYED_IN_FILE"},
            {"SATNA_REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED", "REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED"},
            {"SATNA_REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED", "REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED"},
            {"SATNA_C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED", "C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED"},
            {"SATNA_C2C_REJECTED_IN_CENTRAL_BANK", "C2C_REJECTED_IN_CENTRAL_BANK"},
            {"SATNA_C2C_PONIED_IN_CENTRAL_BANK", "C2C_PONIED_IN_CENTRAL_BANK"},
        };

       
    }
}