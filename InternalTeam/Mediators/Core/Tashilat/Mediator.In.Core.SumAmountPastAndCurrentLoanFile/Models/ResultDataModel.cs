namespace Mediator.In.Core.SumAmountPastAndCurrentLoanFile.Models
{
    public class ResultDataModel
    {
        public string SumAmountPastLoanFile { get; set; }
        public string SumAmountCurrentLoanFile { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                SumAmountPastLoanFile = response.SumAmountPastLoanFile,
                SumAmountCurrentLoanFile = response.SumAmountCurrentLoanFile
            };
        }
    }

   
}
