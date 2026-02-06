using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.SendTashilatZamen.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;            

            var outputRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:SendTashilatZamen>
                                    {(jsonObject == null ? string.Empty :
                                 $@"{(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.BankCode}</tem:bankCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}
                                    {(jsonObject.ContainsKey("zmntprcnt") ? $@"<tem:zmntPrcnt>{inputRequest.ZmntPrcnt}</tem:zmntPrcnt>" : string.Empty)}

                                    {(jsonObject.ContainsKey("customer") ?
                                       $@"<tem:customer> 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("customertype") ? $@"<sam:CustomerType>{inputRequest.Customer.CustomerType}</sam:CustomerType>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("legalid") ? $@"<sam:LegalId>{inputRequest.Customer.LegalId}</sam:LegalId>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("nationalcd") ? $@"<sam:NationalCd>{inputRequest.Customer.NationalCd}</sam:NationalCd>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("sex") ? $@"<sam:Sex>{inputRequest.Customer.Sex}</sam:Sex>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("shahabcd") ? $@"<sam:ShahabCd>{inputRequest.Customer.ShahabCd}</sam:ShahabCd>" : string.Empty)}                                                    
                                          </tem:customer>"

                                       : string.Empty)}
                                    ")}
                                </tem:SendTashilatZamen>
                            </soapenv:Body>
                        </soapenv:Envelope>";
            
            return outputRequest;
        }        
    }
}
