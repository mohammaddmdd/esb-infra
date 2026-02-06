namespace Mediator.In.Core.PersonalAccessible.Models
{
    public class OutputRequest
    {
        public static string CreateXmlRequest(string personnelCode,string branchCode,string username,string password, string coreBranchCode, string ip)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{coreBranchCode}"">
                                <usecase name=""personnel-accessible-usecase-service"">
                                    <parameter key=""branchId"" value=""select br.id from Branch as br where br.code = '{branchCode}'"" type=""query""/>
                                    <parameter key=""personnelCode"" value =""{personnelCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
