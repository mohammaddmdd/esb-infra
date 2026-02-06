namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Models
{
    public class ResultDataModelTest
    {
        public string FileNumber { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                FileNumber = response.ChangeLoanFileBranchVO?.FileNumber
            };
        }
    }
}
