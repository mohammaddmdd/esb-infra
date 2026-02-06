namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Models
{
    internal class OutputRequestTest
    {
        public static string Create(InputRequestTest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""issue-ilc-credit-service"">
                                    <parameter key=""creditNumber"" value=""{inputRequest.CreditNumber}""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
