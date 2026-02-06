using Newtonsoft.Json.Linq;
using System.Text;

namespace Mediator.Ex.Samat.SendTashilatNewAsli.Models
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
                         <tem:SendTashilatNewAsli>
                             <tem:tashilatNewAsli>
                                {(jsonObject == null ? string.Empty :
                                 $@"{(jsonObject.ContainsKey("arzcode") ? $@"<sam:ArzCode>{inputRequest.ArzCode}</sam:ArzCode>" : string.Empty)}
                                    {(jsonObject.ContainsKey("arzrate") ? $@"<sam:ArzRate>{inputRequest.ArzRate}</sam:ArzRate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("arztastype") ? $@"<sam:ArzTasType>{inputRequest.ArzTasType}</sam:ArzTasType>" : string.Empty)}
                                    {(jsonObject.ContainsKey("bankthdam") ? $@"<sam:BankThdAm>{inputRequest.BankThdAm}</sam:BankThdAm>" : string.Empty)}
                                    {(jsonObject.ContainsKey("benefitam") ? $@"<sam:BenefitAm>{inputRequest.BenefitAm}</sam:BenefitAm>" : string.Empty)}
                                    {(jsonObject.ContainsKey("benefitrate") ? $@"<sam:BenefitRate>{inputRequest.BenefitRate}</sam:BenefitRate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("estemhaldate") ? $@"<sam:EstemhalDate>{inputRequest.EstemhalDate}</sam:EstemhalDate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("estemhaltype") ? $@"<sam:EstemhalType>{inputRequest.EstemhalType}</sam:EstemhalType>" : string.Empty)}
                                    {(jsonObject.ContainsKey("firstmatdate") ? $@"<sam:FirstMatDate>{inputRequest.FirstMatDate}</sam:FirstMatDate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("ghrdate") ? $@"<sam:GhrDate>{inputRequest.GhrDate}</sam:GhrDate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("ghrtype") ? $@"<sam:GhrType>{inputRequest.GhrType}</sam:GhrType>" : string.Empty)}
                                    {(jsonObject.ContainsKey("govermentam") ? $@"<sam:GovermentAm>{inputRequest.GovermentAm}</sam:GovermentAm>" : string.Empty)}
                                    {(jsonObject.ContainsKey("lastmatdate") ? $@"<sam:LastMatDate>{inputRequest.LastMatDate}</sam:LastMatDate>" : string.Empty)}
                                    {(jsonObject.ContainsKey("originalam") ? $@"<sam:OriginalAm>{inputRequest.OriginalAm}</sam:OriginalAm>" : string.Empty)}
                                    {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}")}
                             </tem:tashilatNewAsli>
                         </tem:SendTashilatNewAsli>
                         </soapenv:Body>
                    </soapenv:Envelope>";            

            return outputRequest;
        }

        public static string CreateV3(string body, InputRequest inputRequest)
        {
            if (inputRequest is null && !string.IsNullOrWhiteSpace(body))
                return null;

            var jsonObject = !string.IsNullOrWhiteSpace(body) ? JObject.Parse(body.ToLower()) : null;

            var sb = new StringBuilder();

            sb.AppendLine(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">");
            sb.AppendLine("<soapenv:Header/>");
            sb.AppendLine("<soapenv:Body>");
            sb.AppendLine("<tem:SendTashilatNewAsli>");
            sb.AppendLine("<tem:tashilatNewAsli>");

            if (jsonObject != null)
            {
                if (jsonObject.ContainsKey("arzcode"))
                    sb.AppendLine($"<sam:ArzCode>{inputRequest.ArzCode}</sam:ArzCode>");

                if (jsonObject.ContainsKey("arztastype"))
                    sb.AppendLine($"<sam:ArzTasType>{inputRequest.ArzTasType}</sam:ArzTasType>");

                if (jsonObject.ContainsKey("bankthdam"))
                    sb.AppendLine($"<sam:BankThdAm>{inputRequest.BankThdAm}</sam:BankThdAm>");

                if (jsonObject.ContainsKey("benefitam"))
                    sb.AppendLine($"<sam:BenefitAm>{inputRequest.BenefitAm}</sam:BenefitAm>");

                if (jsonObject.ContainsKey("benefitrate"))
                    sb.AppendLine($"<sam:BenefitRate>{inputRequest.BenefitRate}</sam:BenefitRate>");

                if (jsonObject.ContainsKey("feeamount"))
                    sb.AppendLine($"<sam:FeeAmount>{inputRequest.FeeAmount}</sam:FeeAmount>");

                if (jsonObject.ContainsKey("firstmatdate"))
                    sb.AppendLine($"<sam:FirstMatDate>{inputRequest.FirstMatDate}</sam:FirstMatDate>");

                if (jsonObject.ContainsKey("ghrdate"))
                    sb.AppendLine($"<sam:GhrDate>{inputRequest.GhrDate}</sam:GhrDate>");

                if (jsonObject.ContainsKey("govbenefitam"))
                    sb.AppendLine($"<sam:GovBenefitAm>{inputRequest.GovBenefitAm}</sam:GovBenefitAm>");

                if (jsonObject.ContainsKey("govoriginalam"))
                    sb.AppendLine($"<sam:GovOriginalAm>{inputRequest.GovOriginalAm}</sam:GovOriginalAm>");

                if (jsonObject.ContainsKey("lastmatdate"))
                    sb.AppendLine($"<sam:LastMatDate>{inputRequest.LastMatDate}</sam:LastMatDate>");

                if (jsonObject.ContainsKey("requestnum"))
                    sb.AppendLine($"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>");
            }

            sb.AppendLine("</tem:tashilatNewAsli>");
            sb.AppendLine("</tem:SendTashilatNewAsli>");
            sb.AppendLine("</soapenv:Body>");
            sb.AppendLine("</soapenv:Envelope>");

            return sb.ToString();
            
        }
    }
}

