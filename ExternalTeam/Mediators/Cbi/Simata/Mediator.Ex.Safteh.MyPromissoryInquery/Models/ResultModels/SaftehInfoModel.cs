using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels
{
    public class SaftehInfo
    {
        public string Role { get; set; }

        public string PromissoryId { get; set; }

        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerSanaCode { get; set; }

        public long? IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientSanaCode { get; set; }

        public long? RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public long? Amount { get; set; }

        public string DueDate { get; set; }

        public string Description { get; set; }

        public long? PaymentId { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public string State { get; set; }

        public List<GuarantorResult> Guarantors { get; set; }

        public List<EndorsementResult> Endorsements { get; set; }

        internal static SaftehInfo Set(InfoResponse info)
        {
            if (info == null)
                return null;

            return new SaftehInfo
            {
                Role = info.Role,
                PromissoryId = info.PromissoryId,
                IssuerType = info.IssuerType,
                IssuerNN = info.IssuerNN,
                IssuerSanaCode = info.IssuerSanaCode,
                IssuerCellphone = info.IssuerCellphone,
                IssuerFullName = info.IssuerFullName,
                IssuerAccountNumber = info.IssuerAccountNumber,
                IssuerAddress = info.IssuerAddress,
                RecipientType = info.RecipientType,
                RecipientNN = info.RecipientNN,
                RecipientSanaCode = info.RecipientSanaCode,
                RecipientCellphone = info.RecipientCellphone,
                RecipientFullName = info.RecipientFullName,
                RecipientAddress = info.RecipientAddress,
                Amount = info.Amount,
                DueDate = info.DueDate,
                Description = info.Description,
                PaymentId = info.PaymentId,
                CreationDate = info.CreationDate,
                CreationTime = info.CreationTime,
                State = info.State,
                Guarantors = info.Guarantors?.Select(GuarantorResult.Set).ToList(),
                Endorsements = info.Endorsements?.Select(EndorsementResult.Set).ToList()
            };
        }
    }
}
