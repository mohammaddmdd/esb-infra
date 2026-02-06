namespace Mediator.Cbi.PolPay.ACMT022.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <Document xmlns=""urn:iso:std:iso:20022:tech:xsd:acmt.022.001.03"">
                          <IdModAdvc>
                            <Assgnmt>                            
                              <MsgId>{inputRequest.MessageIdentification}</MsgId>
                              <CreDtTm>{inputRequest.CreationDateTime}</CreDtTm>
                              <Assgnr>
                                <Agt>
                                  <FinInstnId>
                                    <BICFI>{inputRequest.AssignerBankBIC}</BICFI>
                                    {(!string.IsNullOrWhiteSpace(inputRequest.AssignerBankName) ? $@"<Nm>{inputRequest.AssignerBankName}</Nm>" : string.Empty)}                                    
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
                            <Mod>
                              <Id>{inputRequest.IdentificationCode}</Id>
                              <OrgnlPtyAndAcctId>
                                <Pty>
                                  {(!string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.OriginalPartyName) ? $@"<Nm>{inputRequest.OriginalInfo.OriginalPartyName}</Nm>" : string.Empty)}                                  
                                  <CtctDtls>
                                    {(!string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.OriginalPartyPrefix) ? $@"<NmPrfx>{inputRequest.OriginalInfo.OriginalPartyPrefix}</NmPrfx>" : string.Empty)}
                                    {(!string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.OriginalPartyFamilyName) ? $@"<Nm>{inputRequest.OriginalInfo.OriginalPartyFamilyName}</Nm>" : string.Empty)} 
                                    <MobNb>{inputRequest.OriginalInfo?.OriginalPartyMobileNumber}</MobNb>
                                  </CtctDtls>
                                </Pty>
                              </OrgnlPtyAndAcctId>
                              <UpdtdPtyAndAcctId>
                                <Pty>
                                  {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyName) ? $@"<Nm>{inputRequest.UpdatedInfo.UpdatedPartyName}</Nm>" : string.Empty)}                                  
                                  <PstlAdr>
                                    {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyAddressLine) ? $@"<AdrLine>{inputRequest.UpdatedInfo.UpdatedPartyAddressLine}</AdrLine>" : string.Empty)}                                    
                                  </PstlAdr>
                                  <CtctDtls>
                                    {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyNamePrefix) ? $@"<NmPrfx>{inputRequest.UpdatedInfo.UpdatedPartyNamePrefix}</NmPrfx>" : string.Empty)}
                                    {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyFamilyName) ? $@"<Nm>{inputRequest.UpdatedInfo.UpdatedPartyFamilyName}</Nm>" : string.Empty)}
                                    {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyMobileNumber) ? $@"<MobNb>{inputRequest.UpdatedInfo.UpdatedPartyMobileNumber}</MobNb>" : string.Empty)}
                                    {(!string.IsNullOrWhiteSpace(inputRequest.UpdatedInfo?.UpdatedPartyEmailAddress) ? $@"<EmailAdr>{inputRequest.UpdatedInfo.UpdatedPartyEmailAddress}</EmailAdr>" : string.Empty)}                                    
                                  </CtctDtls>
                                </Pty>
                                <Acct>
                                  <Id>
                                    <IBAN>{inputRequest.UpdatedInfo?.UpdatedPartyIBAN}</IBAN>
                                  </Id>
                                  <Tp>
                                    <Prtry>{inputRequest.UpdatedInfo?.UpdatedPartyIBANStatus}</Prtry>
                                  </Tp>
                                </Acct>
                              </UpdtdPtyAndAcctId>
                            </Mod>
                          </IdModAdvc>
                        </Document>";

            return xml;
        }
    }
}
