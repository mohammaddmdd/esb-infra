using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.EditTashilatNewAsli.Models
{
    public class OutputRequest
    {
        public static string Create(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var samatXml =
                $@"<?xml version=""1.0"" encoding=""utf-8""?>
                   <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:EditTashilatNewAsli>         
                                    {(jsonObject == null ? string.Empty :
                                      $@"
                                            {(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode type=""string"">{inputRequest.BankCode}</tem:bankCode>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode type=""string"">{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum type=""string"">{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("fieldname") ? $@"<tem:fieldName type=""string"">{inputRequest.FieldName}</tem:fieldName>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("fieldnewvalue1") ? $@"<tem:fieldNewValue1 type=""string"">{inputRequest.FieldNewValue1}</tem:fieldNewValue1>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("fieldnewvalue2") ? $@"<tem:fieldNewValue2 type=""string"">{inputRequest.FieldNewValue2}</tem:fieldNewValue2>" : string.Empty)} 
                                            {(jsonObject.ContainsKey("fieldnewvalue3") ? $@"<tem:fieldNewValue3 type=""string"">{inputRequest.FieldNewValue3}</tem:fieldNewValue3>" : string.Empty)} 
                                        "
                                     )}                                                                                                                                                                                                                    
                                </tem:EditTashilatNewAsli>
                            </soapenv:Body>
                        </soapenv:Envelope>";            

            return samatXml;
        }
    }
}
