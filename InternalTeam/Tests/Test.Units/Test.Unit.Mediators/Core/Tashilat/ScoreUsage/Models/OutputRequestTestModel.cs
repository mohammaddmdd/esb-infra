namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models
{
    public class OutputRequestTest
    {
        public static string Create(InputRequestTest inputRequest, string username, string password, string ip, string currentBranch, string requestTransactionId)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""save-deposit-score-usage"" transactionId=""{requestTransactionId}"">
                                        <parameter key=""fromDate"" value=""{inputRequest.FromDate}"" />
                                        <parameter key=""toDate"" value=""{inputRequest.ToDate}""/>
                                        <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" />
                                        <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" />
                                        <parameter key=""depositLoanType"" value=""{inputRequest.DepositLoanType.ToString("0.0")}"" />
                                        <parameter key=""depositLoanName"" value=""{inputRequest.DepositLoanName}"" />
                                        <parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode.ToString("0.0")}"" />
                                        <parameter key=""returnTerm"" value=""{inputRequest.ReturnTerm.ToString("0.0")}"" />
                                        <parameter key=""loanRate"" value=""{inputRequest.LoanRate.ToString("0.0")}"" />
                                        <parameter key=""waitingTerm"" value=""{inputRequest.WaitingTerm.ToString("0.0")}"" />
                                        <parameter key=""score"" value=""{inputRequest.Score.ToString("0.0")}"" />
                                        <parameter key=""amountCalculated"" value=""{inputRequest.AmountCalculated.ToString("0.0")}"" />
                                        <parameter key=""maxLoanAmount"" value=""{inputRequest.MaxLoanAmount.ToString("0.0")}"" />
                                        <parameter key=""location"" value=""{inputRequest.Location}"" />
                                 </usecase>
                            </usecases>
                        </list>";
        }
    }
}