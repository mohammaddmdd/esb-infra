
namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatZamen.Models
{
    public class OutputRequestTest
    {
        public static string Create(InputRequestTest input)
        {
            var samatReq = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:sam=""http://schemas.datacontract.org/2004/07/Samat.Base.DataContract"">
                            <soapenv:Header/>
                            <soapenv:Body>
                                <tem:SendTashilatZamen>
                                    <tem:bankCode>{input.BankCode}</tem:bankCode>
                                    <tem:shobeCode>{input.ShobeCode}</tem:shobeCode>
                                    <tem:requestNum>{input.RequestNum}</tem:requestNum>
                                    <tem:zmntPrcnt>{input.ZmntPrcnt}</tem:zmntPrcnt>
                                    <tem:customer>
                                        <sam:CustomerType>{input.Customer.CustomerType}</sam:CustomerType>
                                        <sam:LegalId>{(string.IsNullOrWhiteSpace(input.Customer.LegalId) ? "0" : input.Customer.LegalId)}</sam:LegalId>
                                        <sam:NationalCd>{(string.IsNullOrWhiteSpace(input.Customer.NationalCd) ? "0" : input.Customer.NationalCd)}</sam:NationalCd>
                                        <sam:Sex>{input.Customer.Sex}</sam:Sex>
                                        <sam:ShahabCd>{input.Customer.ShahabCd}</sam:ShahabCd>
                                    </tem:customer>
                                </tem:SendTashilatZamen>
                            </soapenv:Body>
                        </soapenv:Envelope>";
            return samatReq;
        }
    }
}
