using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models
{
    public class OutputRequest
    {
        public static string CreateV2(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                   xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                   xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <soap:Body>
                            <GetEstelamAsli xmlns=""http://tempuri.org/"">
                                {(jsonObject == null ? string.Empty :
                             $@"{(jsonObject.ContainsKey("estlmid") ? $@"<estlmId type=""string"">{inputRequest.EstlmId}</estlmId>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrtype") ? $@"<cstmrType type=""string"">{inputRequest.CstmrType}</cstmrType>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrshenase") ? $@"<cstmrShenase type=""string"">{inputRequest.CstmrShenase}</cstmrShenase>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrname") ? $@"<cstmrName type=""string"">{inputRequest.CstmrName}</cstmrName>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrlname") ? $@"<cstmrLName type=""string"">{inputRequest.CstmrLName}</cstmrLName>" : string.Empty)}")}                               
                            </GetEstelamAsli>
                        </soap:Body>
                    </soap:Envelope>";
        }

        public static string CreateV3(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null; 

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                   xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                   xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <soap:Body>
                            <GetEstelamAsli xmlns=""http://tempuri.org/"">
                                {(jsonObject == null ? string.Empty :
                             $@"{(jsonObject.ContainsKey("estlmid") ? $@"<estlmId type=""string"">{inputRequest.EstlmId}</estlmId>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrtype") ? $@"<cstmrType type=""string"">{inputRequest.CstmrType}</cstmrType>" : string.Empty)}
                                {(jsonObject.ContainsKey("cstmrshenase") ? $@"<cstmrShenase type=""string"">{inputRequest.CstmrShenase}</cstmrShenase>" : string.Empty)}")}                              
                            </GetEstelamAsli>
                        </soap:Body>
                    </soap:Envelope>";
        }
    }
}
