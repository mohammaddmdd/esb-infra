using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class OutputRequest
    {
        public PichakHolder holder { get; set; }
        public List<PichakReceiver> receivers { get; set; }
        public List<PichakSigner> signers { get; set; }
        public string sayadId { get; set; }
        public int acceptTransfer { get; set; }
        public int? giveBack { get; set; }
        public string description { get; set; }
        public string toIban { get; set; }
        public string reason { get; set; }
        
        internal static OutputRequest Create(InputRequest model)
        {
            if (model == null)
                return null;

            return new OutputRequest
            {
                holder = PichakHolder.Set(model.Holder),
                receivers = model.Receivers?.Select(PichakReceiver.Set).ToList(),
                signers = model.Signers?.Select(PichakSigner.Set).ToList(),
                sayadId = model.SayadId,
                acceptTransfer = model.AcceptTransfer,
                giveBack = model.GiveBack,
                description = model.Description,
                toIban = model.ToIban,
                reason = model.Reason
            };
        }
    }

    public class PichakHolder
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakHolder Set(PureHolder model)
        {
            if (model == null)
                return null;

            return new PichakHolder
            {
                shahabId = model.ShahabId,
                idCode = model.IdCode,
                idType = model.IdType
            };
        }
    }

    public class PichakReceiver
    {
        public string name { get; set; }
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakReceiver Set(PureReceiver model)
        {
            if (model == null)
                return null;

            return new PichakReceiver
            {
                name = model.Name,
                shahabId = model.ShahabId,
                idCode = model.IdCode,
                idType = model.IdType
            };
        }
    }
   
    public class PichakSigner
    {
        public PichakNaturalSigner signer { get; set; }
        public int legalStamp { get; set; }
       
        internal static PichakSigner Set(PureSigner model)
        {
            if (model == null)
                return null;

            return new PichakSigner
            {
                signer = PichakNaturalSigner.Set(model.Signer),
                legalStamp = model.LegalStamp
            };
        }
    }

    public class PichakNaturalSigner
    {
        public string name { get; set; }
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
        
        internal static PichakNaturalSigner Set(NaturalSigner model)
        {
            if (model == null)
                return null;

            return new PichakNaturalSigner
            {
                name = model.Name,
                shahabId = model.ShahabId,
                idCode = model.IdCode,
                idType = model.IdType
            };
        }
    }

}
