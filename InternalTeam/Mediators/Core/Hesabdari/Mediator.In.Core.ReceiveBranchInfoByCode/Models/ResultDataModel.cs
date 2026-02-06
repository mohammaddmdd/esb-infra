namespace Mediator.In.Core.ReceiveBranchInfoByCode.Models
{

    public class ResultDataModel
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string PhoneNumber { get; set; }
        public string Fax { get; set; }
        public string Address { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return new ResultDataModel()
            {
                BranchCode = responseModel?.ReceiveBranchinfoService?.Branchcode,
                BranchName = responseModel?.ReceiveBranchinfoService?.BranchName,
                PhoneNumber = responseModel?.ReceiveBranchinfoService?.PhoneNumber,
                Fax = responseModel?.ReceiveBranchinfoService?.Fax,
                Address = responseModel?.ReceiveBranchinfoService?.Address
            };
        }
    }
}


