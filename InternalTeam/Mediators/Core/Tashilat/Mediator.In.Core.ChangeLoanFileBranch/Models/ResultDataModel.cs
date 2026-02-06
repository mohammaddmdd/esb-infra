namespace Mediator.In.Core.ChangeLoanFileBranch.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = response.ChangeLoanFileBranchVO?.FileNumber
            };
        }
    }
}
