

namespace Mediator.Pichak.ChequeRevoke
{
    public class PichakRequestModel
    {
        public string sayadId { get; set; }
        public string revokeDate { get; set; }
        public PichakRevoker revoker { get; set; }
        public PichakRevokerAgent revokerAgent { get; set; }
    }

    #region PichakRevoker

    public abstract class PichakRevokerBase
    {
        public string shahabId { get; set; }
        public string idCode { get; set; }
        public int idType { get; set; }
    }
    public class PichakRevoker : PichakRevokerBase
    {

    }
    public class PichakRevokerAgent : PichakRevokerBase
    {

    }

    #endregion

}
