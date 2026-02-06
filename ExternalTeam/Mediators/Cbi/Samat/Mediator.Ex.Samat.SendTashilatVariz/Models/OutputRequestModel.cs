using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Samat.SendTashilatVariz.Models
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
                                    <tem:SendTashilatVariz>
                                        <tem:tashilatVariz>
                                            {(jsonObject == null ? string.Empty :
                                         $@"{(jsonObject.ContainsKey("actcode") ? $@"<sam:ActCode>{inputRequest.ActCode}</sam:ActCode>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ambedehikolbnft") ? $@"<sam:AmBedehiKolBnft>{inputRequest.AmBedehiKolBnft}</sam:AmBedehiKolBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ambedehikolorg") ? $@"<sam:AmBedehiKolOrg>{inputRequest.AmBedehiKolOrg}</sam:AmBedehiKolOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amdirkard") ? $@"<sam:AmDirkard>{inputRequest.AmDirkard}</sam:AmDirkard>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ameltezam") ? $@"<sam:AmEltezam>{inputRequest.AmEltezam}</sam:AmEltezam>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammashkukbnft") ? $@"<sam:AmMashkukBnft>{inputRequest.AmMashkukBnft}</sam:AmMashkukBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammashkukorg") ? $@"<sam:AmMashkukOrg>{inputRequest.AmMashkukOrg}</sam:AmMashkukOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammoavaghbnft") ? $@"<sam:AmMoavaghBnft>{inputRequest.AmMoavaghBnft}</sam:AmMoavaghBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammoavaghorg") ? $@"<sam:AmMoavaghOrg>{inputRequest.AmMoavaghOrg}</sam:AmMoavaghOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsarresidbnft") ? $@"<sam:AmSarResidBnft>{inputRequest.AmSarResidBnft}</sam:AmSarResidBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsarresidorg") ? $@"<sam:AmSarResidOrg>{inputRequest.AmSarResidOrg}</sam:AmSarResidOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsukhtorg") ? $@"<sam:AmSukhtOrg>{inputRequest.AmSukhtOrg}</sam:AmSukhtOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("bankcode") ? $@"<sam:BankCode>{inputRequest.BankCode}</sam:BankCode>" : string.Empty)}
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}                                            
                                            {(jsonObject.ContainsKey("shobecode") ? $@"<sam:ShobeCode>{inputRequest.ShobeCode}</sam:ShobeCode>" : string.Empty)}                                            
                                            {(jsonObject.ContainsKey("varizdate") ? $@"<sam:VarizDate>{inputRequest.VarizDate}</sam:VarizDate>" : string.Empty)}")}
                                        </tem:tashilatVariz>
                                    </tem:SendTashilatVariz>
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
                                    <tem:SendTashilatVariz>
                                        <tem:tashilatVariz>
                                            {(jsonObject == null ? string.Empty :
                                         $@"{(jsonObject.ContainsKey("actcode") ? $@"<sam:ActCode>{inputRequest.ActCode}</sam:ActCode>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ambedehikolbnft") ? $@"<sam:AmBedehiKolBnft>{inputRequest.AmBedehiKolBnft}</sam:AmBedehiKolBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ambedehikolorg") ? $@"<sam:AmBedehiKolOrg>{inputRequest.AmBedehiKolOrg}</sam:AmBedehiKolOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ameltezam") ? $@"<sam:AmEltezam>{inputRequest.AmEltezam}</sam:AmEltezam>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammashkukbnft") ? $@"<sam:AmMashkukBnft>{inputRequest.AmMashkukBnft}</sam:AmMashkukBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammashkukorg") ? $@"<sam:AmMashkukOrg>{inputRequest.AmMashkukOrg}</sam:AmMashkukOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammoavaghbnft") ? $@"<sam:AmMoavaghBnft>{inputRequest.AmMoavaghBnft}</sam:AmMoavaghBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ammoavaghorg") ? $@"<sam:AmMoavaghOrg>{inputRequest.AmMoavaghOrg}</sam:AmMoavaghOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("ampeigiri") ? $@"<sam:AmPeigiri>{inputRequest.AmPeigiri}</sam:AmPeigiri>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsarresidbnft") ? $@"<sam:AmSarResidBnft>{inputRequest.AmSarResidBnft}</sam:AmSarResidBnft>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsarresidorg") ? $@"<sam:AmSarResidOrg>{inputRequest.AmSarResidOrg}</sam:AmSarResidOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("amsukhtorg") ? $@"<sam:AmSukhtOrg>{inputRequest.AmSukhtOrg}</sam:AmSukhtOrg>" : string.Empty)}
                                            {(jsonObject.ContainsKey("bankcode") ? $@"<sam:BankCode>{inputRequest.BankCode}</sam:BankCode>" : string.Empty)}
                                            {(jsonObject.ContainsKey("govremainbnftam") ? $@"<sam:GovRemainBnftAm>{inputRequest.GovRemainBnftAm}</sam:GovRemainBnftAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("govremainorgam") ? $@"<sam:GovRemainOrgAm>{inputRequest.GovRemainOrgAm}</sam:GovRemainOrgAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("notpaidam") ? $@"<sam:NotPaidAm>{inputRequest.NotPaidAm}</sam:NotPaidAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("notpaidcount") ? $@"<sam:NotPaidCount>{inputRequest.NotPaidCount}</sam:NotPaidCount>" : string.Empty)}
                                            {(jsonObject.ContainsKey("paidbenefitam") ? $@"<sam:PaidBenefitAm>{inputRequest.PaidBenefitAm}</sam:PaidBenefitAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("paidorgam") ? $@"<sam:PaidOrgAm>{inputRequest.PaidOrgAm}</sam:PaidOrgAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("remainedam") ? $@"<sam:RemainedAm>{inputRequest.RemainedAm}</sam:RemainedAm>" : string.Empty)}")}
                                            {(jsonObject.ContainsKey("remainedcount") ? $@"<sam:RemainedCount>{inputRequest.RemainedCount}</sam:RemainedCount>" : string.Empty)}
                                            {(jsonObject.ContainsKey("requestnum") ? $@"<sam:RequestNum>{inputRequest.RequestNum}</sam:RequestNum>" : string.Empty)}                                            
                                            {(jsonObject.ContainsKey("shobecode") ? $@"<sam:ShobeCode>{inputRequest.ShobeCode}</sam:ShobeCode>" : string.Empty)}                                            
                                            {(jsonObject.ContainsKey("varizdate") ? $@"<sam:VarizDate>{inputRequest.VarizDate}</sam:VarizDate>" : string.Empty)}
                                            {(jsonObject.ContainsKey("watchbnftam") ? $@"<sam:WatchBnftAm>{inputRequest.WatchBnftAm}</sam:WatchBnftAm>" : string.Empty)}
                                            {(jsonObject.ContainsKey("watchorgam") ? $@"<sam:WatchOrgAm>{inputRequest.WatchOrgAm}</sam:WatchOrgAm>" : string.Empty)}
                                        </tem:tashilatVariz>
                                    </tem:SendTashilatVariz>
                                </soapenv:Body>
                            </soapenv:Envelope>";

            return outputRequest;
        }
    }
}
