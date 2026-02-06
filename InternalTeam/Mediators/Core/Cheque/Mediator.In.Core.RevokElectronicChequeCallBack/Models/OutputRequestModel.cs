namespace Mediator.In.Core.RevokElectronicChequeCallBack.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, string username, string password, string ip, string currentBranch)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
   <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""chakad-revoke-cheque-service"">
            <parameter key=""revokeRequestId"" value=""{inputRequest.RequestId}"" type=""constant""/>
            <parameter key=""signatureProcessResult"" value=""{inputRequest.ProcessResult}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
