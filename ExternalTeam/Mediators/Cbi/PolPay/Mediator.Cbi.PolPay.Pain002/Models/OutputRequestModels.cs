namespace Mediator.Cbi.PolPay.Pain002.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <Document xmlns=""urn:iso:std:iso:20022:tech:xsd:pain.002.001.12"">
                            <CstmrPmtStsRpt>
                                <GrpHdr>
                                    <MsgId>{inputRequest.MessageIdentification}</MsgId>
                                    <CreDtTm>{inputRequest.CreationDateTime}</CreDtTm>
                                    <DbtrAgt>
                                        <FinInstnId>
                                            <BICFI>{inputRequest.DbtrAgtBic}</BICFI>                                            
                                        </FinInstnId>
                                    </DbtrAgt>
                                </GrpHdr>
                                <OrgnlGrpInfAndSts>
                                    <OrgnlMsgId>{inputRequest.OriginalInfo?.OriginalMessageIdentification}</OrgnlMsgId>
                                    <OrgnlMsgNmId>{inputRequest.OriginalInfo?.OriginalMessageNameId}</OrgnlMsgNmId>
                                    <OrgnlCreDtTm>{inputRequest.OriginalInfo?.OriginalCreateDateTime}</OrgnlCreDtTm>  
                                    <GrpSts>{inputRequest.OriginalInfo?.Status}</GrpSts>                                                                      
                                    {(!StsRsnInfHasValue(inputRequest) ? string.Empty :
                                        $@"<StsRsnInf>
                                                <Rsn>
                                                    <Cd>{(!string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.ReasonCode) ? inputRequest.OriginalInfo.ReasonCode : string.Empty)}</Cd>
                                                </Rsn>
                                                <AddtlInf>{(!string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.ReasonDescription) ? inputRequest.OriginalInfo.ReasonDescription : string.Empty)}</AddtlInf>
                                           </StsRsnInf>"
                                    )}                                    
                                </OrgnlGrpInfAndSts>
                                {(!OrgnlPmtInfAndStsHasValue(inputRequest) ? string.Empty :
                                   $@"<OrgnlPmtInfAndSts>
                                        {(!string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalPolPacsMessageId) ? $"<OrgnlPmtInfId>{inputRequest.OriginalPolPacs.OriginalPolPacsMessageId}</OrgnlPmtInfId>" : string.Empty)} 
                                        {(!string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalPolAmount) ? $"<OrgnlCtrlSum>{inputRequest.OriginalPolPacs.OriginalPolAmount}</OrgnlCtrlSum>" : string.Empty)}                                                                                 
                                        <StsRsnInf>
                                            <Orgtr>
                                                {(!string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalTransactionNameId) ? $"<Nm>{inputRequest.OriginalPolPacs.OriginalTransactionNameId}</Nm>" : string.Empty)}                                                
                                            </Orgtr>
                                        </StsRsnInf>
                                        <TxInfAndSts>
                                            {(!string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalAcceptanceDateTime) ? $"<AccptncDtTm>{inputRequest.OriginalPolPacs.OriginalAcceptanceDateTime}</AccptncDtTm>" : string.Empty)}                                           
                                        </TxInfAndSts>
                                      </OrgnlPmtInfAndSts>"
                                )}                                                                      
                            </CstmrPmtStsRpt>
                        </Document> ";

            return xml;
        }

        #region Private Methods

        private static bool OrgnlPmtInfAndStsHasValue(InputRequest inputRequest)
        {
            return !string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalPolPacsMessageId) || !string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalPolAmount) ||
                   !string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalTransactionNameId) || !string.IsNullOrWhiteSpace(inputRequest.OriginalPolPacs?.OriginalAcceptanceDateTime);
        }

        private static bool StsRsnInfHasValue(InputRequest inputRequest)
        {
            return !string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.ReasonCode) || !string.IsNullOrWhiteSpace(inputRequest.OriginalInfo?.ReasonDescription);
        }

        #endregion
    }
}
