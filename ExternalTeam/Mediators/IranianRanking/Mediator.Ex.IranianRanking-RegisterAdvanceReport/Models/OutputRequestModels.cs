namespace Mediator.Ex.IranianRanking.RegisterAdvanceReport.Models
{
    public class OutputRequest
    {
        public string NationalCode { get; set; }
        public string BranchCode { get; set; }
        public string UserName { get; set; }
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                BranchCode = inputRequest.BranchCode,
                UserName = inputRequest.UserName
            };
        }
    }
}
