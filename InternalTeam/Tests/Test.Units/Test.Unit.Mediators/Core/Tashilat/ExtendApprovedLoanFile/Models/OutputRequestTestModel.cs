namespace Test.Unit.Mediators.Core.Tashilat.ExtendApprovedLoanFile.Models
{
    internal class OutputRequestTest
    {
        public static string Create(InputRequestTest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""extend-approved-loanFile-wrapper"">
                                        <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}"" />
                                        <parameter key=""extendDuration"" value=""{inputRequest.ExtendDuration}""/>
                                        <parameter key=""periodAmount"" value=""{string.Join('#', inputRequest.PeriodAmount)}"" />
                                        <parameter key=""periodInterest"" value=""{string.Join('#', inputRequest.PeriodInterest)}"" />
                                        <parameter key=""periodDate"" value=""{string.Join('#', inputRequest.PeriodDate)}"" />
                                        <parameter key=""location"" value=""{inputRequest.Location}"" />
                                 </usecase>
                            </usecases>
                        </list>";
        }
    }
}
