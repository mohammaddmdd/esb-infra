using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.InnerBankCashing
{
    public class PichakRequest
    {
        public string sayadId { get; set; }
        public string serialNo { get; set; }
        public string fromIban { get; set; }
        public long cashingAmount { get; set; }
        public string cashingDueDate { get; set; }
        public int chequeType { get; set; }
        public int chequeMedia { get; set; }
        public List<PichakHolder> holders { get; set; }
        public string holderIban { get; set; }
        public string requestDate { get; set; }
        public int bounceCheque { get; set; }
        public PichakChequeCarrier chequeCarrier { get; set; }
        public int bankCashingResult { get; set; }
        public string cashierBankCode { get; set; }
        public string cashierBranchCode { get; set; }
        public int undoCashing { get; set; }

        internal static PichakRequest Set(RequestModel model)
        {
            if (model == null)
                return null;

            return new PichakRequest
            {
                sayadId = model.SayadId,
                serialNo = model.SerialNo,
                bankCashingResult = model.BankCashingResult,
                bounceCheque = model.BounceCheque,
                cashierBankCode = model.CashierBankCode,
                cashierBranchCode = model.CashierBranchCode,
                cashingAmount = model.CashingAmount,
                undoCashing = model.UndoCashing,
                cashingDueDate = model.CashingDueDate,
                chequeCarrier = PichakChequeCarrier.Set(model.ChequeCarrier),
                chequeMedia = model.ChequeMedia,
                chequeType = model.ChequeType,
                fromIban = model.FromIban,
                holderIban = model.HolderIban,
                holders = model.Holders?.Select(PichakHolder.Set).ToList(),
                requestDate = model.RequestDate
            };
        }
    }

    public class PichakHolder
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakHolder Set(Holder model)
        {
            if (model == null)
                return null;

            return new PichakHolder
            {
                idCode = model.IdCode,
                idType = model.IdType,
                shahabId = model.ShahabId
            };
        }
    }

    public class PichakChequeCarrier
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakChequeCarrier Set(ChequeCarrier model)
        {
            if (model == null)
                return null;

            return new PichakChequeCarrier
            {
                idType = model.IdType,
                shahabId = model.ShahabId,
                idCode = model.IdCode
            };
        }
    }
}
