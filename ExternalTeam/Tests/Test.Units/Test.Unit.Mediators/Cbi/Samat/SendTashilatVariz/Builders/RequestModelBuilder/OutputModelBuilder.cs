using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.RequestModelBuilder
{
    public class OutputModelBuilder
    {
        public static string Create(InputRequestTest ValidModel)
        {
            var samatReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                <soapenv:Header/>
                                <soapenv:Body>
                                    <tem:SendTashilatVariz>
                                        <tem:tashilatVariz>
                                            <sam:ActCode>{ValidModel.ActCode}</sam:ActCode>
                                            <sam:AmBedehiKolBnft>{ValidModel.AmBedehiKolBnft}</sam:AmBedehiKolBnft>
                                            <sam:AmBedehiKolOrg>{ValidModel.AmBedehiKolOrg}</sam:AmBedehiKolOrg>
                                            <sam:AmDirkard>{ValidModel.AmDirkard}</sam:AmDirkard>
                                            <sam:AmEltezam>{ValidModel.AmEltezam}</sam:AmEltezam>
                                            <sam:AmMashkukBnft>{ValidModel.AmMashkukBnft}</sam:AmMashkukBnft>
                                            <sam:AmMashkukOrg>{ValidModel.AmMashkukOrg}</sam:AmMashkukOrg>
                                            <sam:AmMoavaghBnft>{ValidModel.AmMoavaghBnft}</sam:AmMoavaghBnft>
                                            <sam:AmMoavaghOrg>{ValidModel.AmMoavaghOrg}</sam:AmMoavaghOrg>
                                            <sam:AmSarResidBnft>{ValidModel.AmSarResidBnft}</sam:AmSarResidBnft>
                                            <sam:AmSarResidOrg>{ValidModel.AmSarResidOrg}</sam:AmSarResidOrg>
                                            <sam:AmSukhtOrg>{ValidModel.AmSukhtOrg}</sam:AmSukhtOrg>
                                            <sam:BankCode>{ValidModel.BankCode}</sam:BankCode>
                                            <sam:RequestNum>{ValidModel.RequestNum}</sam:RequestNum>
                                            <sam:ShobeCode>{ValidModel.ShobeCode}</sam:ShobeCode>
                                            <sam:VarizDate>{ValidModel.VarizDate}</sam:VarizDate>
                                        </tem:tashilatVariz>
                                    </tem:SendTashilatVariz>
                                </soapenv:Body>
                            </soapenv:Envelope>";

            return samatReq;
        }
    }
}
