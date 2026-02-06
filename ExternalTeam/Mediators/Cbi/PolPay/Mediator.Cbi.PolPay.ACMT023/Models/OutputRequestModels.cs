namespace Mediator.Cbi.PolPay.ACMT023.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                            <Document xmlns=""urn:iso:std:iso:20022:tech:xsd:acmt.023.001.03"">
                              <IdVrfctnReq>
                                <Assgnmt>
                                  <MsgId>{inputRequest.MessageIdentification}</MsgId>
                                  <CreDtTm>{inputRequest.CreationDateTime}</CreDtTm>
                                  <Assgnr>
                                    <Agt>
                                      <FinInstnId>
                                        <BICFI>{inputRequest.AssignerBankBIC}</BICFI>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.AssignerBankName) ? $@"<Nm>{inputRequest.AssignerBankName}</Nm>" : string.Empty )}                                        
                                      </FinInstnId>
                                      <BrnchId>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.AssignerBranchId) ? $@"<Id>{inputRequest.AssignerBranchId}</Id>" : string.Empty)}                                        
                                        {(!string.IsNullOrWhiteSpace(inputRequest.AssignerBranchName) ? $@"<Nm>{inputRequest.AssignerBranchName}</Nm>" : string.Empty)}
                                      </BrnchId>
                                    </Agt>
                                  </Assgnr>
                                  <Assgne>
                                    <Agt>
                                      <FinInstnId>
                                        <BICFI>{inputRequest.AssigneeBankBIC}</BICFI>
                                        <Nm>{inputRequest.AssigneeBankName}</Nm>
                                      </FinInstnId>
                                    </Agt>
                                  </Assgne>
                                </Assgnmt>
                                <Vrfctn>
                                  <Id>{inputRequest.Verification?.IdentificationCode}</Id>
                                  <PtyAndAcctId>
                                    <Pty>
                                      <Nm>{inputRequest.Verification?.PartyName}</Nm>                                     
                                      <PstlAdr>
                                        <PstCd>{inputRequest.Verification?.PartyPostalCode}</PstCd>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.Verification?.PartyAddressLine) ? $@"<AdrLine>{inputRequest.Verification.PartyAddressLine}</AdrLine>" : string.Empty)}                                                                                
                                      </PstlAdr>
                                      <Id>
                                        <PrvtId>
                                          <DtAndPlcOfBirth>
                                            <BirthDt>{inputRequest.Verification?.PartyBirthDate}</BirthDt>
                                            <CityOfBirth>{inputRequest.Verification?.PartyCityOfBirth}</CityOfBirth>
                                            <CtryOfBirth>{inputRequest.Verification?.PartyCountryOfBirth}</CtryOfBirth>
                                          </DtAndPlcOfBirth>
                                          <Othr>
                                            <Id>{inputRequest.Verification?.PartyId}</Id>
                                          </Othr>
                                        </PrvtId>
                                      </Id>
                                      <CtctDtls>
                                        <NmPrfx>{inputRequest.Verification?.PartyNamePrefix}</NmPrfx>
                                        <Nm>{inputRequest.Verification?.PartyFamilyName}</Nm>
                                        <MobNb>{inputRequest.Verification?.PartyMobileNumber}</MobNb>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.Verification?.PartyEmailAddress) ? $@"<EmailAdr>{inputRequest.Verification.PartyEmailAddress}</EmailAdr>" : string.Empty)}                                       
                                      </CtctDtls>
                                    </Pty>
                                    <Acct>
                                      <Id>
                                        <IBAN>{inputRequest.Verification?.PartyIBAN}</IBAN>
                                      </Id>
                                      <Tp>
                                        <Prtry>{inputRequest.Verification?.PartyIBANStatus}</Prtry>
                                      </Tp>
                                    </Acct>
                                  </PtyAndAcctId>
                                </Vrfctn>
                              </IdVrfctnReq>
                            </Document>";
            
            return xml;
        }
    }
}
