
namespace Mediator.In.Core.ScoreUsage.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch,string requestTransactionId)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""save-deposit-score-usage"" transactionId=""{requestTransactionId}"">
                                        <parameter key=""fromDate"" value=""{inputRequest.FromDate}"" />
                                        <parameter key=""toDate"" value=""{inputRequest.ToDate}""/>
                                        <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" />
                                        <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" />
                                        <parameter key=""depositLoanType"" value=""{inputRequest.DepositLoanType}"" />
                                        <parameter key=""depositLoanName"" value=""{inputRequest.DepositLoanName}"" />
                                        <parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode}"" />
                                        <parameter key=""returnTerm"" value=""{inputRequest.ReturnTerm}"" />
                                        <parameter key=""loanRate"" value=""{inputRequest.LoanRate}"" />
                                        <parameter key=""waitingTerm"" value=""{inputRequest.WaitingTerm}"" />
                                        <parameter key=""score"" value=""{inputRequest.Score}"" />
                                        <parameter key=""amountCalculated"" value=""{inputRequest.AmountCalculated}"" />
                                        <parameter key=""maxLoanAmount"" value=""{inputRequest.MaxLoanAmount}"" />
                                        <parameter key=""location"" value=""{inputRequest.Location}"" />
                                 </usecase>
                            </usecases>
                        </list>";
        }
    }
}