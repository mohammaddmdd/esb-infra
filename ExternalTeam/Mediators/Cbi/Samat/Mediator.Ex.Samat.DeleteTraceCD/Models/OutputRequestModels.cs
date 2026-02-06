using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.DeleteTraceCD.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;            

            var outputRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:DeleteTraceCD>
                                        {(jsonObject == null ? string.Empty :
                                     $@"{(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.BankCode}</tem:bankCode>" : string.Empty)}
                                        {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)}
                                        {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}")}
                                    </tem:DeleteTraceCD>
                                </soapenv:Body>
                             </soapenv:Envelope>";

            return outputRequest;
        }
    }
}
