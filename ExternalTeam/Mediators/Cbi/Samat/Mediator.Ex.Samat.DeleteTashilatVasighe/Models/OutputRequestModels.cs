using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.DeleteTashilatVasighe.Models
{
    public class OutputRequest
    {
        public static string Set(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var samatReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:DeleteTashilatVasighe>
                                       {(jsonObject == null ? string.Empty :
                                       $@"{(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}                               
                                       {(jsonObject.ContainsKey("priority") ? $@"<tem:priority>{inputRequest.Priority}</tem:priority>" : string.Empty)}")}
                                    </tem:DeleteTashilatVasighe>
                                </soapenv:Body>
                              </soapenv:Envelope>";

            return samatReq;
        }
    }
}
