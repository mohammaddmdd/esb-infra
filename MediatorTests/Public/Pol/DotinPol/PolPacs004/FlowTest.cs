using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolPacs004
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolPacs004.Mediator>
    {
        public static IEnumerable<object[]> BadInputs;

        static FlowTest()
        {
            BadInputs = new List<object[]>()
            {
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId></MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm></CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs></NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy="""">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR""></TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt></IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd></SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId></RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId></OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId></OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId></OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy="""">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR""></OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy="""">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR""></RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC></BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt></IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd></Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry></Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd></Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm></Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN>IR690170000000512687432001</IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                 new object[]{  @"<?xml version=""1.0"" encoding=""UTF-8""?> <Document> <pacs.004.001.01> <GrpHdr> <MsgId>AAAA13980729093800000000042</MsgId> <CreDtTm>1398-07-29T09: 38: 00</CreDtTm> <NbOfTxs>1</NbOfTxs> <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <SttlmInf> <SttlmMtd>CLRG</SttlmMtd> <ClrSys> <Prtry>IIP</Prtry> </ClrSys> </SttlmInf> </GrpHdr> <TxInf> <RtrId>AAAA13980729093800000000042</RtrId> <OrgnlGrpInf> <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId> <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId> </OrgnlGrpInf> <OrgnlInstrId>123123</OrgnlInstrId> <OrgnlEndToEndId>1234</OrgnlEndToEndId> <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId> <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt> <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt> <ChrgBr>SLEV</ChrgBr> <RtrRsnInf> <RtrOrgtr> <Id> <OrgId> <BIC>AAAAIRTHXXX</BIC> </OrgId> </Id> </RtrOrgtr> <RtrRsn> <Prtry>RR01</Prtry> </RtrRsn> </RtrRsnInf> <OrgnlTxRef> <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt> <PmtTpInf> <SvcLvl> <Cd>SEPA</Cd> </SvcLvl> <LclInstrm> <Prtry>INST</Prtry> </LclInstrm> </PmtTpInf> <Purp> <Cd>IPAY</Cd> </Purp> <RmtInf> <Ustrd>XXXX</Ustrd> </RmtInf> <Dbtr> <Nm>bbbb</Nm> <PstlAdr> <AdrLine>1559874563</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000005611598456</Id> <IdTp>B1183349-P02</IdTp> </OthrId> </PrvtId> </Id> </Dbtr> <DbtrAcct> <Id> <IBAN></IBAN> </Id> </DbtrAcct> <DbtrAgt> <FinInstnId> <BIC>BBBBIRTHXXX</BIC> </FinInstnId> </DbtrAgt> <CdtrAgt> <FinInstnId> <BIC>AAAAIRTHXXX</BIC> </FinInstnId> </CdtrAgt> <Cdtr> <Nm>Creditor</Nm> <PstlAdr> <AdrLine>54122987451</AdrLine> <Ctry>IR</Ctry> </PstlAdr> <Id> <PrvtId> <OthrId> <Id>1000001159745628</Id> <IdTp>B5589642-P02</IdTp> </OthrId> </PrvtId> </Id> </Cdtr> <CdtrAcct> <Id> <IBAN>IR160190000001853497200009</IBAN> </Id> </CdtrAcct> </OrgnlTxRef> </TxInf> </pacs.004.001.01> </Document>" },
                
            };
        }

        [Theory]
        [MemberData(nameof(BadInputs))]
        public async Task RequestBody_ValidationError(string inputModel)
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputModel);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Theory]
        [InlineData("", "BBBBIRTHXXX", "AAAAIRTHXXX", "2021-04-20T13:56:30", "1400-01-31T13:56:30")]
        [InlineData("CT-1400-01-31-0000000445", "", "AAAAIRTHXXX", "2021-04-20T13:56:30", "1400-01-31T13:56:30")]
        [InlineData("CT-1400-01-31-0000000445", "BBBBIRTHXXX", "", "2021-04-20T13:56:30", "1400-01-31T13:56:30")]
        [InlineData("CT-1400-01-31-0000000445", "BBBBIRTHXXX", "AAAAIRTHXXX", "", "1400-01-31T13:56:30")]
        [InlineData("CT-1400-01-31-0000000445", "BBBBIRTHXXX", "AAAAIRTHXXX", "2021-04-20T13:56:30", "")]
        public async Task RequestHeader_ValidationError(string txId, string crdtrBic, string dbtrBic, string grgDate, string slrDate)
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ txId} },
                {"x-creditor-bic",new string[]{ crdtrBic } },
                {"x-debtor-bic",new string[]{ dbtrBic } },
                {"x-ip-date-time-gregorian",new string[]{ grgDate } },
                {"x-ip-date-time-solar",new string[]{ slrDate } },
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Fact]
        public async Task ValidData_success_return_error200()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                           <Document>
                                           <pacs.004.001.01>
                                           <GrpHdr>
                                               <MsgId>AAAA13980729093800000000042</MsgId>
                                               <CreDtTm>1398-07-29T09: 38: 00</CreDtTm>
                                               <NbOfTxs>1</NbOfTxs>
                                               <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt>
                                               <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt>
                                               <SttlmInf>
                                                   <SttlmMtd>CLRG</SttlmMtd>
                                                   <ClrSys>
                                                       <Prtry>IIP</Prtry>
                                                   </ClrSys>
                                               </SttlmInf>
                                           </GrpHdr>
                                           <TxInf>
                                               <RtrId>AAAA13980729093800000000042</RtrId>
                                               <OrgnlGrpInf>
                                                   <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId>
                                                   <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId>
                                               </OrgnlGrpInf>
                                               <OrgnlInstrId>123123</OrgnlInstrId>
                                               <OrgnlEndToEndId>1234</OrgnlEndToEndId>
                                               <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId>
                                               <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt>
                                               <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt>
                                               <ChrgBr>SLEV</ChrgBr>
                                           <RtrRsnInf>
                                               <RtrOrgtr>
                                                   <Id>
                                                   <OrgId>
                                                       <BIC>AAAAIRTHXXX</BIC>
                                                   </OrgId>
                                                   </Id>
                                               </RtrOrgtr>
                                               <RtrRsn>
                                                   <Prtry>RR01</Prtry>
                                               </RtrRsn>
                                           </RtrRsnInf>
                                           <OrgnlTxRef>
                                               <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt>
                                           <PmtTpInf>
                                               <SvcLvl>
                                                   <Cd>SEPA</Cd>
                                               </SvcLvl>
                                               <LclInstrm>
                                                   <Prtry>INST</Prtry>
                                               </LclInstrm>
                                           </PmtTpInf>
                                           <Purp>
                                               <Cd>IPAY</Cd>
                                           </Purp>
                                           <RmtInf>
                                               <Ustrd>XXXX</Ustrd>
                                           </RmtInf>
                                           <Dbtr>
                                               <Nm>bbbb</Nm>
                                               <PstlAdr>
                                                   <AdrLine>1559874563</AdrLine>
                                                   <Ctry>IR</Ctry>
                                               </PstlAdr>
                                               <Id>
                                                   <PrvtId>
                                                       <OthrId>
                                                           <Id>1000005611598456</Id>
                                                           <IdTp>B1183349-P02</IdTp>
                                                       </OthrId>
                                                   </PrvtId>
                                               </Id>
                                           </Dbtr>
                                           <DbtrAcct>
                                               <Id>
                                                   <IBAN>IR690170000000512687432001</IBAN>
                                               </Id>
                                           </DbtrAcct>
                                           <DbtrAgt>
                                               <FinInstnId>
                                               <BIC>BBBBIRTHXXX</BIC>
                                               </FinInstnId>
                                           </DbtrAgt>
                                           <CdtrAgt>
                                               <FinInstnId>
                                               <BIC>AAAAIRTHXXX</BIC>
                                               </FinInstnId>
                                           </CdtrAgt>
                                           <Cdtr>
                                            <Nm>Creditor</Nm>
                                            <PstlAdr>
                                               <AdrLine>54122987451</AdrLine>
                                               <Ctry>IR</Ctry>
                                           </PstlAdr>
                                               <Id>
                                                   <PrvtId>
                                                       <OthrId>
                                                           <Id>1000001159745628</Id>
                                                           <IdTp>B5589642-P02</IdTp>
                                                       </OthrId>
                                                   </PrvtId>
                                               </Id>
                                           </Cdtr>
                                           <CdtrAcct>
                                               <Id>
                                               <IBAN>IR160190000001853497200009</IBAN>
                                               </Id>
                                           </CdtrAcct>
                                           </OrgnlTxRef>
                                           </TxInf>
                                           </pacs.004.001.01>
                                           </Document>");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            DispatcherMessage.IsSuccessStatusCode = true;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :200", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }

        [Fact]
        public async Task ValidData_unsuccess_return_error400_from_pol()
        {
            DispatcherMessage.SetExtraValue("RequestEntranceDateTime", DateTime.Now);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                {"x-tx-id",new string[]{ "CT-1400-01-31-0000000445" } },
                {"x-creditor-bic",new string[]{ "BBBBIRTHXXX" } },
                {"x-debtor-bic",new string[]{ "AAAAIRTHXXX" } },
                {"x-ip-date-time-gregorian",new string[]{ "2021-04-20T13:56:30" } },
                {"x-ip-date-time-solar",new string[]{ "1400-01-31T13:56:30" } },
            };
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                <Document>
                                                <pacs.004.001.01>
                                                <GrpHdr>
                                                    <MsgId>AAAA13980729093800000000042</MsgId>
                                                    <CreDtTm>1398-07-29T09: 38: 00</CreDtTm>
                                                    <NbOfTxs>1</NbOfTxs>
                                                    <TtlRtrdIntrBkSttlmAmt Ccy=""IRR"">100</TtlRtrdIntrBkSttlmAmt>
                                                    <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt>
                                                    <SttlmInf>
                                                        <SttlmMtd>CLRG</SttlmMtd>
                                                        <ClrSys>
                                                            <Prtry>IIP</Prtry>
                                                        </ClrSys>
                                                    </SttlmInf>
                                                </GrpHdr>
                                                <TxInf>
                                                    <RtrId>AAAA13980729093800000000042</RtrId>
                                                    <OrgnlGrpInf>
                                                        <OrgnlMsgId>BBBB13980729093600000000047</OrgnlMsgId>
                                                        <OrgnlMsgNmId>pacs.008.001.01</OrgnlMsgNmId>
                                                    </OrgnlGrpInf>
                                                    <OrgnlInstrId>123123</OrgnlInstrId>
                                                    <OrgnlEndToEndId>1234</OrgnlEndToEndId>
                                                    <OrgnlTxId>BBBB13980729093600000000047</OrgnlTxId>
                                                    <OrgnlIntrBkSttlmAmt Ccy=""IRR"">100</OrgnlIntrBkSttlmAmt>
                                                    <RtrdIntrBkSttlmAmt Ccy=""IRR"">100</RtrdIntrBkSttlmAmt>
                                                    <ChrgBr>SLEV</ChrgBr>
                                                <RtrRsnInf>
                                                    <RtrOrgtr>
                                                        <Id>
                                                        <OrgId>
                                                            <BIC>AAAAIRTHXXX</BIC>
                                                        </OrgId>
                                                        </Id>
                                                    </RtrOrgtr>
                                                    <RtrRsn>
                                                        <Prtry>RR01</Prtry>
                                                    </RtrRsn>
                                                </RtrRsnInf>
                                                <OrgnlTxRef>
                                                    <IntrBkSttlmDt>1398-07-29</IntrBkSttlmDt>
                                                <PmtTpInf>
                                                    <SvcLvl>
                                                        <Cd>SEPA</Cd>
                                                    </SvcLvl>
                                                    <LclInstrm>
                                                        <Prtry>INST</Prtry>
                                                    </LclInstrm>
                                                </PmtTpInf>
                                                <Purp>
                                                    <Cd>IPAY</Cd>
                                                </Purp>
                                                <RmtInf>
                                                    <Ustrd>XXXX</Ustrd>
                                                </RmtInf>
                                                <Dbtr>
                                                    <Nm>bbbb</Nm>
                                                    <PstlAdr>
                                                        <AdrLine>1559874563</AdrLine>
                                                        <Ctry>IR</Ctry>
                                                    </PstlAdr>
                                                    <Id>
                                                        <PrvtId>
                                                            <OthrId>
                                                                <Id>1000005611598456</Id>
                                                                <IdTp>B1183349-P02</IdTp>
                                                            </OthrId>
                                                        </PrvtId>
                                                    </Id>
                                                </Dbtr>
                                                <DbtrAcct>
                                                    <Id>
                                                        <IBAN>IR690170000000512687432001</IBAN>
                                                    </Id>
                                                </DbtrAcct>
                                                <DbtrAgt>
                                                    <FinInstnId>
                                                    <BIC>BBBBIRTHXXX</BIC>
                                                    </FinInstnId>
                                                </DbtrAgt>
                                                <CdtrAgt>
                                                    <FinInstnId>
                                                    <BIC>AAAAIRTHXXX</BIC>
                                                    </FinInstnId>
                                                </CdtrAgt>
                                                <Cdtr>
                                                 <Nm>Creditor</Nm>
                                                 <PstlAdr>
                                                    <AdrLine>54122987451</AdrLine>
                                                    <Ctry>IR</Ctry>
                                                </PstlAdr>
                                                    <Id>
                                                        <PrvtId>
                                                            <OthrId>
                                                                <Id>1000001159745628</Id>
                                                                <IdTp>B5589642-P02</IdTp>
                                                            </OthrId>
                                                        </PrvtId>
                                                    </Id>
                                                </Cdtr>
                                                <CdtrAcct>
                                                    <Id>
                                                    <IBAN>IR160190000001853497200009</IBAN>
                                                    </Id>
                                                </CdtrAcct>
                                                </OrgnlTxRef>
                                                </TxInf>
                                                </pacs.004.001.01>
                                                </Document>");
            DispatcherMessage.EndPointModel = new EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>InvalidInputData</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>اطلاعات ورودي صحيح نیست</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("StatusCode :400", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("x-ip-date-time-gregorian", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
            Assert.Contains("x-ip-date-time-solar", (IDictionary<string, string[]>)DispatcherMessage.ResponseHeaders);
        }
    }
}
