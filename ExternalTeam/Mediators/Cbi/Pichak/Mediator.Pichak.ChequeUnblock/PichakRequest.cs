
namespace Mediator.Pichak.ChequeUnblock
{
    public class PichakRequest
    {
        public string sayadId { get; set; }

        public PichakUnblocker unblocker { get; set; }
        public PichakUnblockerAgent unblockerAgent { get; set; }
        public string requestDate { get; set; }
        public string letterNumber { get; set; }
        public string letterDate { get; set; }

        internal static PichakRequest Set(RequestModel model)
        {
            if (model == null)
                return null;

            return new PichakRequest
            {
                sayadId = model.SayadId,
                requestDate = model.RequestDate,
                letterDate = model.LetterDate,
                letterNumber = model.LetterNumber,
                unblocker = PichakUnblocker.Set(model.Unblocker),
                unblockerAgent = PichakUnblockerAgent.Set(model.UnblockerAgent)
            };
        }

    }

    public class PichakUnblocker
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakUnblocker Set(Unblocker model)
        {
            if (model == null)
                return null;

            return new PichakUnblocker
            {
                shahabId = model.ShahabId,
                idType = model.IdType,
                idCode = model.IdCode
            };
        }
    }

    public class PichakUnblockerAgent
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }

        internal static PichakUnblockerAgent Set(UnblockerAgent model)
        {
            if (model == null)
                return null;

            return new PichakUnblockerAgent
            {
                shahabId = model.ShahabId,
                idType = model.IdType,
                idCode = model.IdCode
            };
        }
    }
}
