using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryInquiry.Models.SubModels
{
    public class ResultData
    {
        public string IssuerType { get; set; }
        public string IssuerNN { get; set; }
        public string IssuerCellphone { get; set; }
        public string IssuerFullName { get; set; }
        public string IssuerAccountNumber { get; set; }
        public string IssuerAddress { get; set; }
        public string RecipientType { get; set; }
        public string RecipientNN { get; set; }
        public string RecipientCellphone { get; set; }
        public string RecipientFullName { get; set; }
        public string PaymentPlace { get; set; }
        public long? Amount { get; set; }
        public long? RemainingAmount { get; set; }
        public string IssuerPostalCode { get; set; }
        public string Description { get; set; }
        public string PaymentId { get; set; }
        public string DueDate { get; set; }
        public string CreationDate { get; set; }
        public string CreationTime { get; set; }
        public string AgentName { get; set; }
        public string EnAgentName { get; set; }
        public string State { get; set; }
        public bool? Transferable { get; set; }
        public bool? IsEndorsed { get; set; }
        public bool? IsGuaranteed { get; set; }
        public string Tpn { get; set; }
        public List<SettlementResult> Settlements { get; set; }
        public List<GuaranteeInfoResult> Guarantors { get; set; }
        public List<RecipientOwnerInfoResult> Endorsements { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null)
                return null;

            return new ResultData
            {
                Tpn = info.Tpn,
                State = info.State,
                Amount = info.Amount,
                DueDate = info.DueDate,
                IssuerNN = info.IssuerNn,
                PaymentId = info.PaymentId,
                AgentName = info.AgentName,
                IsEndorsed = info.IsEndorsed,
                IssuerType = info.IssuerType,
                EnAgentName = info.EnAgentName,
                RecipientNN = info.RecipientNn,
                Description = info.Description,
                Transferable = info.Transferable,
                CreationDate = info.CreationDate,
                PaymentPlace = info.PaymentPlace,
                CreationTime = info.CreationTime,
                IsGuaranteed = info.IsGuaranteed,
                RecipientType = info.RecipientType,
                IssuerAddress = info.IssuerAddress,
                IssuerFullName = info.IssuerFullName,
                IssuerCellphone = info.IssuerCellphone,
                RemainingAmount = info.RemainingAmount,
                IssuerPostalCode = info.IssuerPostalCode,
                RecipientFullName = info.RecipientFullName,
                RecipientCellphone = info.RecipientCellphone,
                IssuerAccountNumber = info.IssuerAccountNumber,
                Endorsements = info.Endorsements.AnyNotNull()? info.Endorsements.Select(RecipientOwnerInfoResult.Create).ToList() : new List<RecipientOwnerInfoResult>(),
                Settlements = info.Settlements.AnyNotNull()? info.Settlements.Select(SettlementResult.Create).ToList() : new List<SettlementResult>(),
                Guarantors = info.Guarantors.AnyNotNull()? info.Guarantors.Select(GuaranteeInfoResult.Create).ToList() : new List<GuaranteeInfoResult>(),
            };
        }
    }
}