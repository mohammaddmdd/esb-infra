using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.SendTashilatNewTakmili.Models
{
    public class OutputRequest
    {
        public static string CreateV2(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;           

            var outputRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                   <soapenv:Header/>
                                   <soapenv:Body>
                                      <tem:SendTashilatNewTakmili>
                                         <tem:tashilatNewTakmili>
                                            {(jsonObject == null ? string.Empty :
                                         $@"{(jsonObject.ContainsKey("bankprcnt") ? $@"<sam:BankPrcnt>{inputRequest.BankPrcnt}</sam:BankPrcnt>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjeband") ? $@"<sam:BoodjeBand>{inputRequest.BoodjeBand}</sam:BoodjeBand>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjetbsr") ? $@"<sam:BoodjeTbsr>{inputRequest.BoodjeTbsr}</sam:BoodjeTbsr>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjeyear") ? $@"<sam:BoodjeYear>{inputRequest.BoodjeYear}</sam:BoodjeYear>" : string.Empty)}
                                            {(jsonObject.ContainsKey("consumeloccd") ? $@"<sam:ConsumeLocCd>{inputRequest.ConsumeLocCd}</sam:ConsumeLocCd>" : string.Empty)}
                                            {(jsonObject.ContainsKey("economicdtl") ? $@"<sam:EconomicDtl>{inputRequest.EconomicDtl}</sam:EconomicDtl>" : string.Empty)}
                                            {(jsonObject.ContainsKey("economicprt") ? $@"<sam:EconomicPrt>{inputRequest.EconomicPrt}</sam:EconomicPrt>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ownertype") ? $@"<sam:OwnerType>{inputRequest.OwnerType}</sam:OwnerType>" : string.Empty)}
                                            {(jsonObject.ContainsKey("personcount") ? $@"<sam:PersonCount>{inputRequest.PersonCount}</sam:PersonCount>" : string.Empty)}
                                            {(jsonObject.ContainsKey("programmade") ? $@"<sam:ProgramMade>{inputRequest.ProgramMade}</sam:ProgramMade>" : string.Empty)}
                                            {(jsonObject.ContainsKey("programno") ? $@"<sam:ProgramNo>{inputRequest.ProgramNo}</sam:ProgramNo>" : string.Empty)}
                                            {(jsonObject.ContainsKey("qestcount") ? $@"<sam:QestCount>{inputRequest.QestCount}</sam:QestCount>" : string.Empty)}
                                            {(jsonObject.ContainsKey("receivegole") ? $@"<sam:ReceiveGole>{inputRequest.ReceiveGole}</sam:ReceiveGole>" : string.Empty)}
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}
                                            {(jsonObject.ContainsKey("tafkiktas") ? $@"<sam:TafkikTas>{inputRequest.TafkikTas}</sam:TafkikTas>" : string.Empty)}
                                            {(jsonObject.ContainsKey("tarhtype") ? $@"<sam:TarhType>{inputRequest.TarhType}</sam:TarhType>" : string.Empty)}
                                            {(jsonObject.ContainsKey("tasresource") ? $@"<sam:TasResource>{inputRequest.TasResource}</sam:TasResource>" : string.Empty)}
                                            {(jsonObject.ContainsKey("usetype") ? $@"<sam:UseType>{inputRequest.UseType}</sam:UseType>" : string.Empty)}")}
                                         </tem:tashilatNewTakmili>
                                      </tem:SendTashilatNewTakmili>
                                   </soapenv:Body>
                                </soapenv:Envelope>";            

            return outputRequest;
        }

        public static string CreateV3(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var outputRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                   <soapenv:Header/>
                                   <soapenv:Body>
                                      <tem:SendTashilatNewTakmili>
                                         <tem:tashilatNewTakmili>
                                            {(jsonObject == null ? string.Empty :
                                         $@"{(jsonObject.ContainsKey("bankprcnt") ? $@"<sam:BankPrcnt>{inputRequest.BankPrcnt}</sam:BankPrcnt>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjeband") ? $@"<sam:BoodjeBand>{inputRequest.BoodjeBand}</sam:BoodjeBand>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjetbsr") ? $@"<sam:BoodjeTbsr>{inputRequest.BoodjeTbsr}</sam:BoodjeTbsr>" : string.Empty)}
                                            {(jsonObject.ContainsKey("boodjeyear") ? $@"<sam:BoodjeYear>{inputRequest.BoodjeYear}</sam:BoodjeYear>" : string.Empty)}
                                            {(jsonObject.ContainsKey("consumeloccd") ? $@"<sam:ConsumeLocCd>{inputRequest.ConsumeLocCd}</sam:ConsumeLocCd>" : string.Empty)}
                                            {(jsonObject.ContainsKey("economicdtl") ? $@"<sam:EconomicDtl>{inputRequest.EconomicDtl}</sam:EconomicDtl>" : string.Empty)}
                                            {(jsonObject.ContainsKey("economicprt") ? $@"<sam:EconomicPrt>{inputRequest.EconomicPrt}</sam:EconomicPrt>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ownertype") ? $@"<sam:OwnerType>{inputRequest.OwnerType}</sam:OwnerType>" : string.Empty)}
                                            {(jsonObject.ContainsKey("personcount") ? $@"<sam:PersonCount>{inputRequest.PersonCount}</sam:PersonCount>" : string.Empty)}
                                            {(jsonObject.ContainsKey("programmade") ? $@"<sam:ProgramMade>{inputRequest.ProgramMade}</sam:ProgramMade>" : string.Empty)}
                                            {(jsonObject.ContainsKey("programno") ? $@"<sam:ProgramNo>{inputRequest.ProgramNo}</sam:ProgramNo>" : string.Empty)}
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}
                                            {(jsonObject.ContainsKey("tarhtype") ? $@"<sam:TarhType>{inputRequest.TarhType}</sam:TarhType>" : string.Empty)}
                                            {(jsonObject.ContainsKey("tasresource") ? $@"<sam:TasResource>{inputRequest.TasResource}</sam:TasResource>" : string.Empty)}
                                            {(jsonObject.ContainsKey("usetype") ? $@"<sam:UseType>{inputRequest.UseType}</sam:UseType>" : string.Empty)}")}
                                         </tem:tashilatNewTakmili>
                                      </tem:SendTashilatNewTakmili>
                                   </soapenv:Body>
                                </soapenv:Envelope>";

            return outputRequest;
        }
    }
}
