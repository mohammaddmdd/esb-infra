using Newtonsoft.Json.Linq;
using Mediator.Ex.Samat.SendZemanatNew.Models;

namespace Mediator.Ex.Samat.SendZemanatNew.Helpers
{
    public static class Generator
    {
        public static string GenerateXml(JObject jsonObject, InputRequest inputRequest)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">       
                            <soapenv:Header/>        
                            <soapenv:Body>         
                                <tem:SendZemanatNew> 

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

                                            {(jsonObject.ContainsKey("zemanatnew") ?
                                       $@"<tem:zemanatNew> 
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("arzcode") ? $@"<sam:ArzCode>{inputRequest.ZemanatNew.ArzCode}</sam:ArzCode>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("arzrate") ? $@"<sam:ArzRate>{inputRequest.ZemanatNew.ArzRate}</sam:ArzRate>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("bankcode") ? $@"<sam:BankCode>{inputRequest.ZemanatNew.BankCode}</sam:BankCode>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("economicdtl") ? $@"<sam:EconomicDtl>{inputRequest.ZemanatNew.EconomicDtl}</sam:EconomicDtl>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("economicprt") ? $@"<sam:EconomicPrt>{inputRequest.ZemanatNew.EconomicPrt}</sam:EconomicPrt>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("lastmatdate") ? $@"<sam:LastMatDate>{inputRequest.ZemanatNew.LastMatDate}</sam:LastMatDate>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("maliatno") ? $@"<sam:MaliatNo>{inputRequest.ZemanatNew.MaliatNo}</sam:MaliatNo>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("ownertype") ? $@"<sam:OwnerType>{inputRequest.ZemanatNew.OwnerType}</sam:OwnerType>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("personcount") ? $@"<sam:PersonCount>{inputRequest.ZemanatNew.PersonCount}</sam:PersonCount>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.ZemanatNew.RequestNum}</sam:RequestNum>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("shobecode") ? $@"<sam:ShobeCode>{inputRequest.ZemanatNew.ShobeCode}</sam:ShobeCode>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("tasresource") ? $@"<sam:TasResource>{inputRequest.ZemanatNew.TasResource}</sam:TasResource>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("zemanatam") ? $@"<sam:ZemanatAm>{inputRequest.ZemanatNew.ZemanatAm}</sam:ZemanatAm>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("zemanatdate") ? $@"<sam:ZemanatDate>{inputRequest.ZemanatNew.ZemanatDate}</sam:ZemanatDate>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("zemanattype") ? $@"<sam:ZemanatType>{inputRequest.ZemanatNew.ZemanatType}</sam:ZemanatType>" : string.Empty)}
                                                {(((JObject)jsonObject["zemanatnew"]).ContainsKey("zemanatwithoutmat") ? $@"<sam:ZemanatWithOutMat>{inputRequest.ZemanatNew.ZemanatWithOutMat}</sam:ZemanatWithOutMat>" : string.Empty)}
                                               </tem:zemanatNew>"

                                       : string.Empty)}                                                                                        
                                        "
                                )}  
                                                                                         
                                </tem:SendZemanatNew>                                    
                            </soapenv:Body>
                         </soapenv:Envelope>";
        }
    }
}