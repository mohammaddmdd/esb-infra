using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.RevokElectronicCheque.Models
{
    public class OutputRequestModel
    {

        internal static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var userName = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var branch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];


 return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{userName}"" password=""{password}"" ip=""{ip}"" currentBranch=""{branch}"">
<usecase name=""persist-chakad-revoke-cheque-request"">
<parameter key=""sayadSerialNumber"" value=""{inputRequest.SayadId}"" type=""constant""/>
<parameter key=""chequeMedia"" value=""{inputRequest.ChequeMedia}"" type=""constant""/>
<parameter key=""revokeDate"" value=""{inputRequest.RevokeDate}"" type=""constant""/>
<parameter key=""revokerShahabId"" value=""{inputRequest.RevokerShahabId}"" type=""constant""/>
<parameter key=""revokerIdCode"" value=""{inputRequest.RevokerIdCode}"" type=""constant""/>
<parameter key=""revokerIdentifierType"" value=""{inputRequest.RevokerIdentifierType}"" type=""constant""/>
<parameter key=""challengeCode"" value=""{inputRequest.ChallengeCode}"" type=""constant""/>
<parameter key=""tokenType"" value=""{inputRequest.TokenType}"" type=""constant""/>
<parameter key=""owner"" value=""{inputRequest.Owner}"" type=""constant""/>
<parameter key=""holder"" value=""{inputRequest.Holder}"" type=""constant""/>
<parameter key=""certificateProfileTypeId"" value=""{inputRequest.CertificateProfileTypeId}"" type=""constant""/>
<parameter key=""certificateAlias"" value=""{inputRequest.CertificateAlias}"" type=""constant""/>             
<parameter key=""serialNumber"" value=""{inputRequest.SerialNo}"" type=""constant""/>             
</usecase>
</usecases>
</list>";
        }
    }
}
