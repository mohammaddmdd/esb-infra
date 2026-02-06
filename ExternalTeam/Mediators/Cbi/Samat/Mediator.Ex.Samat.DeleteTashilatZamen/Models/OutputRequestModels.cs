using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.DeleteTashilatZamen.Models
{
    public class OutputRequest
    {
        public static string Set(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var outputRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                               <soapenv:Header/>
                               <soapenv:Body>
                                  <tem:DeleteTashilatZamen>
                                    {(jsonObject == null ? string.Empty :
                                 $@"{(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.BankCode}</tem:bankCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}
                                    {(jsonObject.ContainsKey("cstmrtype") ? $@"<tem:cstmrType>{inputRequest.CstmrType}</tem:cstmrType>" : string.Empty)}
                                    {(jsonObject.ContainsKey("cstmrshenase") ? $@"<tem:cstmrShenase>{inputRequest.CstmrShenase}</tem:cstmrShenase>" : string.Empty)}")}
                                  </tem:DeleteTashilatZamen>
                               </soapenv:Body>
                            </soapenv:Envelope>";

            return outputRequest;
        }
    }
}
