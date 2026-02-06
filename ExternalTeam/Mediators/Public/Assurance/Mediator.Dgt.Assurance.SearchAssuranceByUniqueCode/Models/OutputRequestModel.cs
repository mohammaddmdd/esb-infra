namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models
{
    public class OutputRequest
    {
        internal static string Create(InputRequest inputRequest ,string username, string passWord)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
             <soapenv:Header/>
             <soapenv:Body>
             <tem:CIIWSPolicyUniqeCode>
             <tem:PolicyUniqeCode>{inputRequest.UniqueCode}</tem:PolicyUniqeCode>
             <tem:Username>{username}</tem:Username>
             <tem:PassWrod>{passWord}</tem:PassWrod>
             </tem:CIIWSPolicyUniqeCode>
             </soapenv:Body>
             </soapenv:Envelope>";
        }
    }
}
