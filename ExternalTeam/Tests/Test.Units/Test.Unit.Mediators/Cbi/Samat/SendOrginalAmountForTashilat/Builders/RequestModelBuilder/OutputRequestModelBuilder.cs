using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static string Create(InputRequestTest ValidModel)
        {
            var samatReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                               <tem:SendOrginalAmountForTashilat>
                                  <tem:bankCode>{ValidModel.BankCode}</tem:bankCode>
                                  <tem:shobeCode>{ValidModel.ShobeCode}</tem:shobeCode>
                                  <tem:requestNum>{ValidModel.RequestNum}</tem:requestNum>
                                  <tem:arzCode>{ValidModel.ArzCode}</tem:arzCode>
                                  <tem:arzRate>{ValidModel.ArzRate}</tem:arzRate>
                                  <tem:orginalAmount>{ValidModel.OrginalAmount}</tem:orginalAmount>
                                  <tem:benefitAmount>{ValidModel.BenefitAmount}</tem:benefitAmount>
                                  <tem:varizDate>{ValidModel.VarizDate}</tem:varizDate>
                                  <tem:paymentAmount>{ValidModel.PaymentAmount}</tem:paymentAmount>
                                  <tem:paymentCount>{ValidModel.PaymentCount}</tem:paymentCount>
                                  <tem:varizType>{ValidModel.VarizType}</tem:varizType>
                                  <tem:contractType>{ValidModel.ContractType}</tem:contractType>
                               </tem:SendOrginalAmountForTashilat>
                            </soapenv:Body>
                         </soapenv:Envelope>";

            return samatReq;
        }
    }
}
