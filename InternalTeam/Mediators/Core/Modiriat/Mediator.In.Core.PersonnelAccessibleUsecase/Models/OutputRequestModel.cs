namespace Mediator.In.Core.PersonnelAccessibleUsecase.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name= ""personnel-accessible-usecase-service"">
            <parameter key=""branchId"" value=""select br.id from Branch as br where br.code = '{inputRequest.BranchId}'"" type=""query""/>
            <parameter key=""personnelCode"" value=""{inputRequest.PersonnelCode}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
