using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Ach.SearchPayaDetails.Models
{
    public class ResultDataModel
    {
        public string EndToEndIdentification { get; set; }
        public string CreateDateTime { get; set; }
        public long? Amount { get; set; }
        public string CreditorIban { get; set; }
        public string DebtorBic { get; set; }
        public string DebtorBranch { get; set; }
        public string State { get; set; }
        public string NewFormatState { get; set; }
        public string SourceComment { get; set; }
        public string InsertDate { get; set; }
        public string CreditorName { get; set; }
        public string CreditorBic { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string CreditorBankName { get; set; }
        public string TransactionId { get; set; }
        public string InstructionIdentification { get; set; }
        public string PersianState { get; set; }
        public string ForeignState { get; set; }
        public string SourceTMBillNumber { get; set; }
        public string DebtorIban { get; set; }
        public string DebtorDepositNumber { get; set; }
        public string RegisterTime { get; set; }


        public string DestinationBankCode { get; set; }

        public static List<ResultDataModel> Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return responseModel.ResultData.Select(item => new ResultDataModel
            {
                EndToEndIdentification = item.EndToEndIdentification,
                CreateDateTime = item.CreateDateTime,
                Amount = item.Amount,
                CreditorIban = item.CreditorIban,
                DebtorBic = item.DebtorBic,
                DebtorBranch = item.DebtorBranch,
                State = GetCore3Status(item.ForeignState),
                NewFormatState = $"{GetCore4Status(item.ForeignState)}({item.PersianState})",
                SourceComment = item.SourceComment,
                InsertDate = item.InsertDate,
                CreditorName = item.CreditorName,
                CreditorBic = item.CreditorBic,
                DocumentNumber = item.DocumentNumber,
                TransactionCode = item.TransactionCode,
                CreditorBankName = item.CreditorBankName,
                TransactionId = item.TransactionId,
                InstructionIdentification = item.InstructionIdentification,
                PersianState = item.PersianState,
                ForeignState = GetCore4Status(item.ForeignState),
                SourceTMBillNumber = item.SourceTMBillNumber,
                DebtorIban = item.DebtorIban,
                DebtorDepositNumber = item.DebtorDepositNumber,
                RegisterTime = item.CreateDateTime.ToPersianDateWithFormat("HH:mm.ss.fff"),
                DestinationBankCode = item.DestinationBankCode,
            }).ToList();
        }

        private static string GetCore3Status(string achStatus)
        {
            if (!string.IsNullOrEmpty(achStatus) && StatusMapping3.TryGetValue(achStatus, out string value))
            {
                return value;
            }
            else
            {
                //throw new MediatorException("ACH status not found", 1138);
                return achStatus;
            }
        }

        private static readonly Dictionary<string, string> StatusMapping3 = new Dictionary<string, string>
        {
            //{ "ACH", "Core3" },
            { "Register", "registered" },
            { "Verify", "registered" },
            { "WriteFile", "sent" },
            { "RejectByCentralBank", "centralbank_rejected" },
            { "ConfirmedByCentralBank", "sent_recieved" },
            { "RejectByDestinationBank", "rejected" },
            { "RejectByDestinationBankAndNotIssued", "rejected" },
            { "Payed", "registered" },
            { "Reversing", "registered" },
            { "Verifying", "registered" },
            { "RejectByCentralBankIssued","centralbank_rejected" },
            { "RejectByDestinationBankIssued", "rejected" },
            { "RejectByCentralBankAndNotIssued", "centralbank_rejected" },
            { "RejectByDestinationBankAndIssuedToTempCreditors", "rejected"},
            {"RejectByCbiBankAndIssuedToTempCreditors",  "centralbank_rejected"},
            {"RejectByCentralBankFormatError","centralbank_rejected"  },
            {"RejectByBranch","registered" },
            {"InternalVerify","registered" }
        };

        private static string GetCore4Status(string achStatus)
        {
            if (!string.IsNullOrEmpty(achStatus) && StatusMapping4.TryGetValue(achStatus, out string value))
            {
                return value;
            }
            else
            {
                //throw new MediatorException("ACH status not found", 1138);
                return achStatus;
            }
        }

        private static readonly Dictionary<string, string> StatusMapping4 = new Dictionary<string, string>
        {
            //{ "ACH", "Core4" },
            { "Register", "ACH_CT_REGISTER_STATE" },
            { "Cancel", "ACH_CT_CANCEL_STATE" },
            { "Verify", "ACH_CT_CONFIRM_STATE" },
            { "WriteFile", "ACH_CT_WRITTEN_IN_FILE_STATE" },
            { "RejectByCentralBank", "ACH_CT_REJECTED_BY_REJ" },
            { "ConfirmedByCentralBank", "ACH_CT_ACCEPTED_BY_RR" },
            { "RejectByCentralBankAndNotIssued", "ACH_CT_REJECTED_BY_REJ_NOT_ISSUED" },
            { "RejectByDestinationBank", "ACH_CT_REJECTED_BY_DEST_BANK_STATE" },
            { "RejectByDestinationBankAndNotIssued", "ACH_CT_REJECTED_BY_DEST_BANK_STATE_NOT_ISSUED" },
            { "Payed", "ACH_CT_REGISTER_AND_PAID_STATE" },
            { "Reversing", "ACH_CT_CANCEL_STATE" },
            { "Verifying", "ACH_CT_REGISTER_STATE" },
            { "RejectByCentralBankIssued","ACH_CT_REJECTED_BY_REJ" },
            {"RejectByDestinationBankIssued","ACH_CT_REJECTED_BY_DEST_BANK_STATE" },
            {"RejectByDestinationBankAndIssuedToTempCreditors" ,  "ACH_CT_REJECTED_BY_DEST_BANK_STATE_NOT_ISSUED"  },
            {"RejectByCbiBankAndIssuedToTempCreditors" ,  "ACH_CT_REJECTED_BY_REJ_NOT_ISSUED" },
            {"RejectByCentralBankFormatError","ACH_CT_REJECTED_BY_RR"  },
            {"RejectByBranch","ACH_CT_CANCEL_IN_ACH_BRANCH_STATE" },
            {"InternalVerify","ACH_CT_INTERNAL_REGISTER_STATE" }
        };
    }
}