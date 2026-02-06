using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder
{
    public class OutputModelBuilder
    {
        public static string Create(InputRequestTest ValidModel)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                                   <soapenv:Header/>
                                   <soapenv:Body>
                                      <tem:SendTashilatNewTakmili>
                                         <tem:tashilatNewTakmili>
                                            <sam:BankPrcnt>{ValidModel.BankPrcnt ?? "0"}</sam:BankPrcnt>
                                            <sam:BoodjeBand>{ValidModel.BoodjeBand ?? "0"}</sam:BoodjeBand>
                                            <sam:BoodjeTbsr>{ValidModel.BoodjeTbsr ?? "0"}</sam:BoodjeTbsr>
                                            <sam:BoodjeYear>{ValidModel.BoodjeYear ?? "0"}</sam:BoodjeYear>
                                            <sam:ProgramMade>{ValidModel.ProgramMade ?? "0"}</sam:ProgramMade>
                                            <sam:ProgramNo>{ValidModel.ProgramNo ?? "0"}</sam:ProgramNo>
                                            <sam:TarhType>{ValidModel.TarhType ?? "0"}</sam:TarhType>
                                            <sam:ConsumeLocCd>{ValidModel.ConsumeLocCd}</sam:ConsumeLocCd>
                                            <sam:EconomicDtl>{ValidModel.EconomicDtl}</sam:EconomicDtl>
                                            <sam:EconomicPrt>{ValidModel.EconomicPrt}</sam:EconomicPrt>
                                            <sam:OwnerType>{ValidModel.OwnerType}</sam:OwnerType>
                                            <sam:PersonCount>{ValidModel.PersonCount}</sam:PersonCount>
                                            <sam:QestCount>{ValidModel.QestCount}</sam:QestCount>
                                            <sam:ReceiveGole>{ValidModel.ReceiveGole}</sam:ReceiveGole>
                                            <sam:RequestNum>{ValidModel.RequestNum}</sam:RequestNum>
                                            <sam:TafkikTas>{ValidModel.TafkikTas}</sam:TafkikTas>
                                            <sam:TasResource>{ValidModel.TasResource}</sam:TasResource>
                                            <sam:UseType>{ValidModel.UseType}</sam:UseType>
                                         </tem:tashilatNewTakmili>
                                      </tem:SendTashilatNewTakmili>
                                   </soapenv:Body>
                                </soapenv:Envelope>";
        }
    }
}
