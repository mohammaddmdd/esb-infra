namespace Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch, string requestTransactionId)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""save-cms-deposit-usage-info"" transactionId=""{requestTransactionId}"">
                                        <parameter key=""fromDate"" value=""{inputRequest.FromDate}""/>
                                        <parameter key=""toDate"" value=""{inputRequest.ToDate}""/>
                                        <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" />
                                        <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" />
                                        <parameter key=""amount"" value=""{inputRequest.Amount}"" />
                                        <parameter key=""branchCode"" value=""{inputRequest.BranchCode}"" />
                                        <parameter key=""usedAmount"" value=""{inputRequest.UsedAmount}"" />
                                        <parameter key=""rate"" value=""{inputRequest.Rate}"" />
                                        <parameter key=""remainingAmount"" value=""{inputRequest.RemainingAmount}"" />
                                        <parameter key=""usedAvgAmount"" value=""{inputRequest.UsedAverageAmount}"" />
                                        <parameter key=""returnTerm"" value=""{inputRequest.ReturnTerm}"" />
                                        <parameter key=""standardRate"" value=""{inputRequest.StandardRate}"" />
                                        <parameter key=""remainingWithRate"" value=""{inputRequest.RemainingWithRate}"" />
                                        <parameter key=""scoreStorageType"" value=""{inputRequest.ScoreStorageType}"" />
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}