namespace Mediator.Sayah.TransferAccountOwner.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest input)
        {
            if (input == null) return null;

            var sayahRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:say=""http://schemas.datacontract.org/2004/07/Sayah.DataContract"">
                                       <soapenv:Header/>
                                       <soapenv:Body>
                                          <tem:TransferAccountOwner>
                                             <tem:bankCode>{input.BankCode}</tem:bankCode>
                                             <tem:followCode>{input.FollowCode}</tem:followCode>
                                             <tem:oldNationalId>{(string.IsNullOrWhiteSpace(input.OldNationalId) ? "0" : input.OldNationalId)}</tem:oldNationalId>
                                             <tem:oldLealId>{(string.IsNullOrWhiteSpace(input.OldLegalId) ? "0" : input.OldLegalId)}</tem:oldLealId>
                                             <tem:oldAccountOwnerType>{input.OldAccountOwnerType}</tem:oldAccountOwnerType>
                                             <tem:newOwner>
                                                <say:CustomerType>{input.NewOwner?.CustomerType}</say:CustomerType>
                                                <say:LegalId>{(string.IsNullOrWhiteSpace(input.NewOwner?.LegalId) ? "0" : input.NewOwner?.LegalId)}</say:LegalId>
                                                <say:NationalCd>{(string.IsNullOrWhiteSpace(input.NewOwner?.NationalCd) ? "0" : input.NewOwner?.NationalCd)}</say:NationalCd>
                                                <say:Sex>{(string.IsNullOrWhiteSpace(input.NewOwner?.Sex) ? "0" : input.NewOwner?.Sex)}</say:Sex>
                                                <say:ShahabCd>{input.NewOwner?.ShahabCd}</say:ShahabCd>
                                                <say:SpecialCases>{(string.IsNullOrWhiteSpace(input.NewOwner?.SpecialCases) ? "0" : input.NewOwner?.SpecialCases)}</say:SpecialCases>
                                             </tem:newOwner>
                                          </tem:TransferAccountOwner>
                                       </soapenv:Body>
                                    </soapenv:Envelope>";


            return sayahRequest;
        }
    }
}
