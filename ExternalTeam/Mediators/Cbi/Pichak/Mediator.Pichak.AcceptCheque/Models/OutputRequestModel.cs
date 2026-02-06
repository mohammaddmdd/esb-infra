
namespace Mediator.Pichak.AcceptCheque.Models
{
    public class OutputRequest
    {
        public string sayadId { get; set; }
        public int accept { get; set; }
        public string acceptDescription { get; set; }
        public PichakAcceptor acceptor { get; set; }
        public PichakAcceptorAgent acceptorAgent { get; set; }
        public string acceptDate { get; set; }

        internal static OutputRequest Create(InputRequest model)
        {
            if (model == null)
                return null;
            return new OutputRequest
            {
                sayadId = model.SayadId,
                accept = model.Accept,
                acceptDescription = model.AcceptDescription,
                acceptor = PichakAcceptor.Set(model.Acceptor),
                acceptorAgent = PichakAcceptorAgent.Set(model.AcceptorAgent),
                acceptDate = model.AcceptDate
            };
        }
    }

    public class PichakAccept
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
    }

    public class PichakAcceptor : PichakAccept
    {
        internal static PichakAcceptor Set(PureAcceptor accepter)
        {
            if (accepter == null)
                return null;
            return new PichakAcceptor
            {
                shahabId = accepter.ShahabId,
                idCode = accepter.IdCode,
                idType = accepter.IdType
            };
        }
    }

    public class PichakAcceptorAgent : PichakAccept
    {
        internal static PichakAcceptorAgent Set(PureAcceptorAgent accepterAgent)
        {
            if (accepterAgent == null)
                return null;
            return new PichakAcceptorAgent
            {
                shahabId = accepterAgent.ShahabId,
                idCode = accepterAgent.IdCode,
                idType = accepterAgent.IdType
            };
        }
    }
}
