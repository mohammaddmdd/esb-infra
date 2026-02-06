
namespace Mediator.In.Core.SearchChequeV2.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string ChequeNumber { get; set; }
        public int? PageNumber { get; set; }
        public int? MaxResult { get; set; }
        public string CommittedDepositNumber { get; set; }
        public string AcquireDepositNumber { get; set; }
        public string SayadRequestCode { get; set; }
        public string ChequeMediaTypeCode { get; set; }
        public string ChequeStateCode { get; set; }
        public string IsBlocked { get; set; }
        public string IsResolvedNegativeEffect { get; set; }
        public string SayadSerialNumber { get; set; }
       
    }

}

