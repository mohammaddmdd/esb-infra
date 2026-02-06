namespace Mediator.DeterminePodStatus.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return  $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""determine-ict-pod-status"" transactionId=""{inputRequest.TransactionId}"">
                                    <parameter key=""transactionIdentification"" value=""{inputRequest.TransactionIdentification}"" type=""constant""/>
                                    <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                    <parameter key=""fromDate"" value=""{inputRequest.FromDate}"" type=""constant""/>
                                    <parameter key=""toDate"" value=""{inputRequest.ToDate}"" type=""constant""/>
                                    <parameter key=""fromTime"" value=""{inputRequest.FromTime}"" type=""constant""/>
                                    <parameter key=""toTime"" value=""{inputRequest.ToTime}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
