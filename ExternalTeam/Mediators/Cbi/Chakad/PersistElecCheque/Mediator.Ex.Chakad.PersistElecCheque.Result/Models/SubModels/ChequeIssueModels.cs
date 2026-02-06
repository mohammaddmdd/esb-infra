
namespace Mediator.Ex.Chakad.PersistElecCheque.Result.Models.SubModels
{
    #region InputRequest
    public class ChequeIssueInput
    {
        public InputCheque Cheque { get; set; }
    }

    public class InputCheque
    {
        public string SayadId { get; set; }

        public List<InputAccountOwner> AccountOwners { get; set; }
    }

    public class InputAccountOwner
    {
        public string IdCode { get; set; }
    }
    #endregion

    #region Response
    public class ChequeIssueResponse
    {
        public string Message { get; set; }
        public int RsCode { get; set; }
    }

    #endregion
}
