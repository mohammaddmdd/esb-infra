using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Models
{
    public class OutputRequest
    {
        public static string Create(string apiUsername, string apiPassword, string keyhanUserId, string keyhanSerialKey, InputRequest inputRequest)
        {
            var requestAsXml =
                    $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:est=""http://est"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <est:getEstelam3T>                             
                             <arg0>{apiUsername}</arg0>                             
                             <arg1>{apiPassword}</arg1>                             
                             <arg2>{keyhanUserId}</arg2>                             
                             <arg3>{keyhanSerialKey}</arg3>                             
                             <arg4>                                
                                <birthDate>{inputRequest.BirthDate}</birthDate>
                                <bookNo>{inputRequest.BookNo}</bookNo>
                                <bookRow>{inputRequest.BookRow}</bookRow>
                                <cardSerial>{inputRequest.CardSerial}</cardSerial>
                                <dateHasPostfix>{inputRequest.DateHasPostfix}</dateHasPostfix>
                                <family>{inputRequest.Family}</family>
                                <familyHasPerfix>{inputRequest.FamilyHasPerfix.ToSafeString()}</familyHasPerfix>
                                <familyHasPostfix>{inputRequest.FamilyHasPostfix.ToSafeString()}</familyHasPostfix>
                                <fatherName>{inputRequest.FatherName}</fatherName>
                                <gender>{inputRequest.Gender}</gender>
                                <name>{inputRequest.Name}</name>
                                <nameHasPerfix>{inputRequest.NameHasPerfix.ToSafeString()}</nameHasPerfix>
                                <nameHasPostfix>{inputRequest.NameHasPostfix.ToSafeString()}</nameHasPostfix>
                                <nin>{inputRequest.Nin}</nin>
                                <officeCode>{inputRequest.OfficeCode}</officeCode>
                                <shenasnameIssueDate>{inputRequest.ShenasnameIssueDate}</shenasnameIssueDate>
                                <shenasnameNo>{inputRequest.ShenasnameNo}</shenasnameNo>
                                <shenasnameSeri>{inputRequest.ShenasnameSeri}</shenasnameSeri>
                                <shenasnameSerial>{inputRequest.ShenasnameSerial}</shenasnameSerial>
                             </arg4>
                          </est:getEstelam3T>
                       </soapenv:Body>
                    </soapenv:Envelope>";

            return requestAsXml;
        }
    }
}
