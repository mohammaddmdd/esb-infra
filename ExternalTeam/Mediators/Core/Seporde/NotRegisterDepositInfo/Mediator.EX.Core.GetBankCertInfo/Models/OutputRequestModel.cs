namespace Mediator.Ex.Core.GetBankCertInfo.Models
{
    public class OutputRequest
    {
        public static string Create(string certId, string username, string password,string ip,string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases currentBranch=""{currentBranch}"" ip=""{ip}"" password=""{password}"" username=""{username}"">
                            <usecase name=""not-register-deposit-info"">
                                <parameter type=""constant"" value=""{certId}"" key=""certId""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
