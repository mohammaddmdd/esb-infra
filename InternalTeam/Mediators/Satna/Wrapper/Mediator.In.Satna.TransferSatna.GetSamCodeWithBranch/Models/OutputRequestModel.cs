namespace Mediator.In.Satna.TransferSatna.GetSamCodeWithBranch.Models
{
    public static class OutputRequestModel
    {
        public static GetSamCodeWithBranchInputRequest CreateGetSamCodeWithBranch(string branchcode)
        {
            return new GetSamCodeWithBranchInputRequest()
            {
                BranchCode = branchcode,
            };
        }
    }
}
