namespace Mediator.In.Core.FileOperationSummaryReport.Models
{
    internal class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""file-operations-summary-report"">
                                        <parameter key=""identifier"" value=""{inputRequest.Identifier}"" type=""constant""/>
                                        <parameter key=""fromDate"" value=""{inputRequest.FromDate}"" type=""constant""/>
                                        <parameter key=""toDate"" value=""{inputRequest.ToDate}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}