using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SaftehV3Hovita.Inquiry.Models.SubModels
{
    public class ResultData
    {
        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string IssuerPostalCode { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string PaymentPlace { get; set; }

        public long? Amount { get; set; }

        public long? RemainingAmount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string State { get; set; }

        public string AgentName { get; set; }

        public string EnAgentName { get; set; }

        public long? PaymentId { get; set; }

        public string Tpn { get; set; }

        public bool? Transferable { get; set; }

        public List<GuarantorResult> Guarantors { get; set; }

        public List<EndorsementResult> Endorsements { get; set; }

        public List<SettlementResult> Settlements { get; set; }

        public bool? IsEndorsed { get; set; }

        public bool? IsGuaranteed { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response?.Info is null) return null;

            return new ResultData
            {
                Endorsements = response.Info.Endorsements != null && response.Info.Endorsements.Any() ? response.Info.Endorsements.Select(EndorsementResult.Create).ToList() : null,
                Settlements = response.Info.Settlements != null && response.Info.Settlements.Any() ? response.Info.Settlements.Select(SettlementResult.Create).ToList() : null,
                Guarantors = response.Info.Guarantors != null && response.Info.Guarantors.Any() ? response.Info.Guarantors.Select(GuarantorResult.Create).ToList() : null,
                IssuerAccountNumber = !string.IsNullOrWhiteSpace(response.Info.IssuerAccountNumber) ? response.Info.IssuerAccountNumber : null,
                RecipientCellphone = !string.IsNullOrWhiteSpace(response.Info.RecipientCellphone) ? response.Info.RecipientCellphone : null,
                RecipientFullName = !string.IsNullOrWhiteSpace(response.Info.RecipientFullName) ? response.Info.RecipientFullName : null,
                IssuerPostalCode = !string.IsNullOrWhiteSpace(response.Info.IssuerPostalCode) ? response.Info.IssuerPostalCode : null,
                IssuerCellphone = !string.IsNullOrWhiteSpace(response.Info.IssuerCellphone) ? response.Info.IssuerCellphone : null,
                IssuerFullName = !string.IsNullOrWhiteSpace(response.Info.IssuerFullName) ? response.Info.IssuerFullName : null,
                IssuerAddress = !string.IsNullOrWhiteSpace(response.Info.IssuerAddress) ? response.Info.IssuerAddress : null,
                RecipientType = !string.IsNullOrWhiteSpace(response.Info.RecipientType) ? response.Info.RecipientType : null,
                PaymentPlace = !string.IsNullOrWhiteSpace(response.Info.PaymentPlace) ? response.Info.PaymentPlace : null,
                CreationDate = !string.IsNullOrWhiteSpace(response.Info.CreationDate) ? response.Info.CreationDate : null,
                CreationTime = !string.IsNullOrWhiteSpace(response.Info.CreationTime) ? response.Info.CreationTime : null,
                RecipientNN = !string.IsNullOrWhiteSpace(response.Info.RecipientNN) ? response.Info.RecipientNN : null,
                EnAgentName = !string.IsNullOrWhiteSpace(response.Info.EnAgentName) ? response.Info.EnAgentName : null,
                Description = !string.IsNullOrWhiteSpace(response.Info.Description) ? response.Info.Description : null,
                IssuerType = !string.IsNullOrWhiteSpace(response.Info.IssuerType) ? response.Info.IssuerType : null,
                AgentName = !string.IsNullOrWhiteSpace(response.Info.AgentName) ? response.Info.AgentName : null,
                IssuerNN = !string.IsNullOrWhiteSpace(response.Info.IssuerNN) ? response.Info.IssuerNN : null,
                DueDate = !string.IsNullOrWhiteSpace(response.Info.DueDate) ? response.Info.DueDate : null,
                State = !string.IsNullOrWhiteSpace(response.Info.State) ? response.Info.State : null,
                Tpn = !string.IsNullOrWhiteSpace(response.Info.Tpn) ? response.Info.Tpn : null,
                RemainingAmount = response.Info.RemainingAmount,
                Transferable = response.Info.Transferable,
                IsGuaranteed = response.Info.IsGuaranteed,
                IsEndorsed = response.Info.IsEndorsed,
                PaymentId = response.Info.PaymentId,
                Amount = response.Info.Amount,
            };
        }
    }
}
