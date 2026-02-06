using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.GetEstelamZamen.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var samatXml =
                $@"
                   <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:GetEstelamZamen> 
                                    {(jsonObject == null ? string.Empty :
                                      $@"
                                            {(jsonObject.ContainsKey("estlmid") ? $@"<tem:estlmId>{inputRequest.EstlmId}</tem:estlmId>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("zamentype") ? $@"<tem:zamenType>{inputRequest.ZamenType}</tem:zamenType>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("zamenshenase") ? $@"<tem:zamenShenase>{inputRequest.ZamenShenase}</tem:zamenShenase>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("zamenname") ? $@"<tem:zamenName>{inputRequest.ZamenName}</tem:zamenName>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("zamenlname") ? $@"<tem:zamenLName>{inputRequest.ZamenLName}</tem:zamenLName>" : string.Empty)} 
                                        "
                                     )}                                                                                                                                                                                                                    
                                </tem:GetEstelamZamen>
                            </soapenv:Body>
                        </soapenv:Envelope>";
            
            return samatXml;
        }
    }
}
