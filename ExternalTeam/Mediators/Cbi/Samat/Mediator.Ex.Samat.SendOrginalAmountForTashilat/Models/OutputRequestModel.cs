using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.SendOrginalAmountForTashilat.Models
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
                               <tem:SendOrginalAmountForTashilat>
                                  {(jsonObject == null ? string.Empty :
                                 $@"{(jsonObject.ContainsKey("bankcode") ? $@"<tem:bankCode>{inputRequest.BankCode}</tem:bankCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("shobecode") ? $@"<tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("requestnum") ? $@"<tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>" : string.Empty)}
                                    {(jsonObject.ContainsKey("arzcode") ? $@"<tem:arzCode>{inputRequest.ArzCode}</tem:arzCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("arzrate") ? $@"<tem:arzRate>{inputRequest.ArzRate}</tem:arzRate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("orginalamount") ? $@"<tem:orginalAmount>{inputRequest.OrginalAmount}</tem:orginalAmount>" : string.Empty)}
                                    {(jsonObject.ContainsKey("benefitamount") ? $@"<tem:benefitAmount>{inputRequest.BenefitAmount}</tem:benefitAmount>" : string.Empty)}
                                    {(jsonObject.ContainsKey("varizdate") ? $@"<tem:varizDate>{inputRequest.VarizDate}</tem:varizDate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("paymentamount") ? $@"<tem:paymentAmount>{inputRequest.PaymentAmount}</tem:paymentAmount>" : string.Empty)}
                                    {(jsonObject.ContainsKey("paymentcount") ? $@"<tem:paymentCount>{inputRequest.PaymentCount}</tem:paymentCount>" : string.Empty)}
                                    {(jsonObject.ContainsKey("variztype") ? $@"<tem:varizType>{inputRequest.VarizType}</tem:varizType>" : string.Empty)}
                                    {(jsonObject.ContainsKey("contracttype") ? $@"<tem:contractType>{inputRequest.ContractType}</tem:contractType>" : string.Empty)}")}
                               </tem:SendOrginalAmountForTashilat>
                            </soapenv:Body>
                         </soapenv:Envelope>";
            
            return outputRequest;
        }        
    }
}
