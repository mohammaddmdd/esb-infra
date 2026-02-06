using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static string Create(InputRequestTest validModel)
        {
            if (validModel == null) return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                         <soapenv:Header/>
                         <soapenv:Body>
                         <tem:SendTashilatNewAsli>
                             <tem:tashilatNewAsli>
                                 <sam:ArzCode>{validModel.ArzCode}</sam:ArzCode>
                                 <sam:ArzRate>{validModel.ArzRate}</sam:ArzRate>
                                 <sam:ArzTasType>{validModel.ArzTasType}</sam:ArzTasType>
                                 <sam:BankThdAm>{validModel.BankThdAm}</sam:BankThdAm>
                                 <sam:BenefitAm>{validModel.BenefitAm}</sam:BenefitAm>
                                 <sam:BenefitRate>{validModel.BenefitRate}</sam:BenefitRate>
                                 <sam:EstemhalDate>{validModel.EstemhalDate}</sam:EstemhalDate>
                                 <sam:EstemhalType>{validModel.EstemhalType}</sam:EstemhalType>
                                 <sam:FirstMatDate>{validModel.FirstMatDate}</sam:FirstMatDate>
                                 <sam:GhrDate>{validModel.GhrDate}</sam:GhrDate>
                                 <sam:GhrType>{validModel.GhrType}</sam:GhrType>
                                 <sam:GovermentAm>{validModel.GovermentAm}</sam:GovermentAm>
                                 <sam:LastMatDate>{validModel.LastMatDate}</sam:LastMatDate>
                                 <sam:OriginalAm>{validModel.OriginalAm}</sam:OriginalAm>
                                 <sam:RequestNum>{validModel.RequestNum}</sam:RequestNum>
                             </tem:tashilatNewAsli>
                         </tem:SendTashilatNewAsli>
                         </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
