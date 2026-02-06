using Newtonsoft.Json.Linq;
using Mediator.Ex.Samat.GetEstelamVasighe.Models;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Helpers
{
    public static class Generator
    {
        public static string GenerateXml(JObject jsonObject, InputRequest inputRequest)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <tem:GetEstelamVasighe>
                                    {(jsonObject == null ? string.Empty :
                                 $@"   {(jsonObject.ContainsKey("estlmid") ? $@"<tem:estlmId>{inputRequest.EstlmId}</tem:estlmId>" : string.Empty)}
                                       {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}
                                       {(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.BankCode}</tem:bankCode>" : string.Empty)}
                                       {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)}
                                  "
                                )}                                                          
                                </tem:GetEstelamVasighe>
                                </soapenv:Body>
                                </soapenv:Envelope>";
        }
    }
}
