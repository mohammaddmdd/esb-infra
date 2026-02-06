using System.Xml.Linq;

namespace Mediator.Cbi.PolPay.Pain012.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            var output = inputRequest.Accepted ? Accepted(inputRequest) : NotAccepted(inputRequest);
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>{XElement.Parse(output).ToString(SaveOptions.DisableFormatting)}";
        }

        #region Private Methods

        public static string Accepted(InputRequest inputRequest)
        {
            var xml = $@"<Document xmlns=""urn:iso:std:iso:20022:tech:xsd:pain.012.001.08"">
                            <MndtAccptncRpt>
                                <GrpHdr>
                                    <MsgId>{inputRequest.MessageIdentification}</MsgId>
                                    <CreDtTm>{inputRequest.CreationDateTime}</CreDtTm>
                                    <InstgAgt>
                                        <FinInstnId>
                                            <BICFI>{inputRequest.DebtorBic}</BICFI>
                                        </FinInstnId>
                                    </InstgAgt>
                                </GrpHdr>
                                <UndrlygAccptncDtls>
                                    <OrgnlMsgInf>
                                        <MsgId>{inputRequest.OriginalMessageIdentification}</MsgId>
                                        <MsgNmId>{inputRequest.OriginalMessageIdentificationName}</MsgNmId>
                                        <CreDtTm>{inputRequest.OriginalCreationDateTime}</CreDtTm>
                                    </OrgnlMsgInf>
                                    <AccptncRslt>
                                        <Accptd>{inputRequest.Accepted.ToString().ToLower()}</Accptd>
                                    </AccptncRslt>
                                    <SplmtryData>
                                        <Envlp>
                                            <any>
                                                <OrgMndtReqId>{inputRequest.OriginalMessageRequestId}</OrgMndtReqId>
                                            </any>
                                        </Envlp>
                                    </SplmtryData>
                                </UndrlygAccptncDtls>
                            </MndtAccptncRpt>
                        </Document>";

            return xml;
        }

        public static string NotAccepted(InputRequest inputRequest)
        {
            var xml = $@"<Document xmlns=""urn:iso:std:iso:20022:tech:xsd:pain.012.001.08"">
                            <MndtAccptncRpt>
                                <GrpHdr>
                                    <MsgId>{inputRequest.MessageIdentification}</MsgId>
                                    <CreDtTm>{inputRequest.CreationDateTime}</CreDtTm>
                                </GrpHdr>
                                <UndrlygAccptncDtls>
                                    <OrgnlMsgInf>
                                        <MsgId>{inputRequest.OriginalMessageIdentification}</MsgId>
                                        <MsgNmId>{inputRequest.OriginalMessageIdentificationName}</MsgNmId>
                                        <CreDtTm>{inputRequest.OriginalCreationDateTime}</CreDtTm>
                                    </OrgnlMsgInf>
                                    <AccptncRslt>
                                        <Accptd>{inputRequest.Accepted}</Accptd>
                                        <RjctRsn>
                                            <Cd>{inputRequest.RejectCode}</Cd>
                                        </RjctRsn>
                                        <AddtlRjctRsnInf>{inputRequest.DescriptionRejectCode}</AddtlRjctRsnInf>
                                    </AccptncRslt>
                                    <SplmtryData>
                                        <Envlp>
                                            <any>
                                                <OrgMndtReqId>{inputRequest.OriginalMessageRequestId}</OrgMndtReqId>
                                            </any>
                                        </Envlp>
                                    </SplmtryData>
                                </UndrlygAccptncDtls>
                            </MndtAccptncRpt>
                        </Document>";

            return xml;
        }

        #endregion
    }
}
