using Newtonsoft.Json.Linq;
using Mediator.Ex.Samat.SendEtebarNew.Models;

namespace Mediator.Ex.Samat.SendEtebarNew.Helpers
{
    public static class Generator
    {
        public static string GenerateXml(JObject jsonObject, InputRequest inputRequest)
        {
            string xml;
            xml = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">       
                            <soapenv:Header/>        
                            <soapenv:Body>         
                                <tem:SendEtebarNew> 

                                    {(jsonObject == null ? string.Empty :
                 $@"
                                            {(jsonObject.ContainsKey("customer") ?
                       $@"<tem:customer> 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("customertype") ? $@"<sam:CustomerType>{inputRequest.Customer.CustomerType}</sam:CustomerType>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("legalid") ? $@"<sam:LegalId>{inputRequest.Customer.LegalId}</sam:LegalId>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("nationalcd") ? $@"<sam:NationalCd>{inputRequest.Customer.NationalCd}</sam:NationalCd>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("sex") ? $@"<sam:Sex>{inputRequest.Customer.Sex}</sam:Sex>" : string.Empty)} 
                                                {(((JObject)jsonObject["customer"]).ContainsKey("shahabcd") ? $@"<sam:ShahabCd>{inputRequest.Customer.ShahabCd}</sam:ShahabCd>" : string.Empty)}                                                    
                                               </tem:customer>"

                       : string.Empty)} 

                                            {(jsonObject.ContainsKey("etebarnew") ?
                                            $@"<tem:etebarNew> 
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("arzcode") ? $@"<sam:ArzCode>{inputRequest.EtebarNew.ArzCode}</sam:ArzCode>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("arzrate") ? $@"<sam:ArzRate>{inputRequest.EtebarNew.ArzRate}</sam:ArzRate>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("bankcode") ? $@"<sam:BankCode>{inputRequest.EtebarNew.BankCode}</sam:BankCode>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("economicdtl") ? $@"<sam:EconomicDtl>{inputRequest.EtebarNew.EconomicDtl}</sam:EconomicDtl>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("economicprt") ? $@"<sam:EconomicPrt>{inputRequest.EtebarNew.EconomicPrt}</sam:EconomicPrt>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("etebaram") ? $@"<sam:EtebarAm>{inputRequest.EtebarNew.EtebarAm}</sam:EtebarAm>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("etebardate") ? $@"<sam:EtebarDate>{inputRequest.EtebarNew.EtebarDate}</sam:EtebarDate>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("etebartype") ? $@"<sam:EtebarType>{inputRequest.EtebarNew.EtebarType}</sam:EtebarType>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("lastmatdate") ? $@"<sam:LastMatDate>{inputRequest.EtebarNew.LastMatDate}</sam:LastMatDate>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("maliatno") ? $@"<sam:MaliatNo>{inputRequest.EtebarNew.MaliatNo}</sam:MaliatNo>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("ownertype") ? $@"<sam:OwnerType>{inputRequest.EtebarNew.OwnerType}</sam:OwnerType>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("personcount") ? $@"<sam:PersonCount>{inputRequest.EtebarNew.PersonCount}</sam:PersonCount>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.EtebarNew.RequestNum}</sam:RequestNum>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("shobecode") ? $@"<sam:ShobeCode>{inputRequest.EtebarNew.ShobeCode}</sam:ShobeCode>" : string.Empty)}
                                                {(((JObject)jsonObject["etebarnew"]).ContainsKey("tasresource") ? $@"<sam:TasResource>{inputRequest.EtebarNew.TasResource}</sam:TasResource>" : string.Empty)}
                                               </tem:etebarNew>"

                       : string.Empty)}                                                                                        
                                        "
                )}  
                                                                                         
                                </tem:SendEtebarNew>                                    
                            </soapenv:Body>
                         </soapenv:Envelope>";
            return xml;
        }
    }
}
