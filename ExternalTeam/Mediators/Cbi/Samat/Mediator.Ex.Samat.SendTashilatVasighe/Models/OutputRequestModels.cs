using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.SendTashilatVasighe.Models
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
                                <tem:SendTashilatVasighe>
                                <tem:vasighe>
                                {(jsonObject == null ? string.Empty :
                                         $@"{(jsonObject.ContainsKey("amount") ? $@"<sam:Amount>{inputRequest.Amount}</sam:Amount>" : string.Empty)}                                                                                       
                                            {(jsonObject.ContainsKey("priority") ? $@"<sam:Priority>{inputRequest.Priority}</sam:Priority>" : string.Empty)}
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}                                            
                                            {(jsonObject.ContainsKey("type") ? $@"<sam:Type>{inputRequest.Type}</sam:Type>" : string.Empty)}")}
                                </tem:vasighe>
                                </tem:SendTashilatVasighe>
                                </soapenv:Body>
                             </soapenv:Envelope>";
           
            return outputRequest;
        }        
    }
}
