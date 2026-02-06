using Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Builders.RequestModelBuilder
{
    public class OutputModelBuilder
    {
        public static string Create(InputRequestTest ValidModel)
        {
            var sayahRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <tem:TransferAccountOwner>
                                             <tem:bankCode>{ValidModel.BankCode}</tem:bankCode>
                                             <tem:followCode>{ValidModel.FollowCode}</tem:followCode>
                                             <tem:oldNationalId>{ValidModel.OldNationalId ?? "0"}</tem:oldNationalId>
                                             <tem:oldLealId>{ValidModel.OldLegalId ?? "0"}</tem:oldLealId>
                                             <tem:oldAccountOwnerType>{ValidModel.OldAccountOwnerType}</tem:oldAccountOwnerType>
                                             <tem:newOwner>
                                                <say:CustomerType>{ValidModel.NewOwner?.CustomerType}</say:CustomerType>
                                                <say:LegalId>{ValidModel.NewOwner?.LegalId ?? "0"}</say:LegalId>
                                                <say:NationalCd>{ValidModel.NewOwner?.NationalCd ?? "0"}</say:NationalCd>
                                                <say:Sex>{ValidModel.NewOwner?.Sex ?? "0"}</say:Sex>
                                                <say:ShahabCd>{ValidModel.NewOwner?.ShahabCd}</say:ShahabCd>
                                                <say:SpecialCases>{ValidModel.NewOwner?.SpecialCases ?? "0"}</say:SpecialCases>
                                             </tem:newOwner>
                                          </tem:TransferAccountOwner>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";

            return sayahRequest;
        }
    }
}
