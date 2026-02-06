using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Globalization;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AchFileGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitSettingsPage();
        }

        private void InitSettingsPage()
        {
            try
            {
                NormalIbansTxt.Text = Settings.Options.NormalIbans.AnyNotNull() && Settings.Options.NormalIbans.Any() ? Settings.Options.NormalIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                RtsIbansTxt.Text = Settings.Options.RealTimeSettlementIbans.AnyNotNull() && Settings.Options.RealTimeSettlementIbans.Any() ? Settings.Options.RealTimeSettlementIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                BlockIbanTxt.Text = Settings.Options.BlockIbans.AnyNotNull() ? Settings.Options.BlockIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                txtClosedIBan.Text = Settings.Options.ClosedIbans.AnyNotNull() ? Settings.Options.ClosedIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                TxtGateTypes.Text = Settings.Options.GateTypes.AnyNotNull() ? Settings.Options.GateTypes.Aggregate((a, b) => a + "\r\n" + b) : "";
                txtInvalidGateType.Text = Settings.Options.InvalidGateTypes.AnyNotNull() ? Settings.Options.InvalidGateTypes.Aggregate((a, b) => a + "\r\n" + b) : "";
                txtMerchantIds.Text = Settings.Options.MerchantIds.AnyNotNull() ? Settings.Options.MerchantIds.Aggregate((a, b) => a + "\r\n" + b) : "";

                PodIbansTxt.Text = Settings.Options.PodNormalIbans.AnyNotNull() ? Settings.Options.PodNormalIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                podRtsIbansTxt.Text = Settings.Options.PodRealTimeSettlementIbans.AnyNotNull() ? Settings.Options.PodRealTimeSettlementIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                TxtPodBlockIbans.Text = Settings.Options.PodBlockIbans.AnyNotNull() ? Settings.Options.PodBlockIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                txtPodClosedIbans.Text = Settings.Options.PodCloseIbans.AnyNotNull() ? Settings.Options.PodCloseIbans.Aggregate((a, b) => a + "\r\n" + b) : "";
                txtPspCodeRst.Text = Settings.Options.PspCodeRst.AnyNotNull() ? Settings.Options.PspCodeRst.Aggregate((a, b) => a + "\r\n" + b) : "";
                TxtPspCodeNotRst.Text = Settings.Options.PspCodeNotRst.AnyNotNull() ? Settings.Options.PspCodeNotRst.Aggregate((a, b) => a + "\r\n" + b) : "";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var random = new Random();

            try
            {
                var countTrx = TxtNormalCount.Text.ToSafeInt() + (TxtNormalDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtShaparakCount.Text.ToSafeInt() + (TxtShaparakDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtShaparakRtsCount.Text.ToSafeInt() + (TxtShaparakRtsDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtBlockCount.Text.ToSafeInt() + (TxtBlockDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtPodNormalCount.Text.ToSafeInt() + (TxtPodNormalDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtPodRtsCount.Text.ToSafeInt() + (TxtPodRtsDuplicateCount.Text.ToSafeInt() * 2) +
                            TxtPodBlockCount.Text.ToSafeInt() + (TxtPodBlockDuplicateCount.Text.ToSafeInt() * 2);


                var d = DateTime.Now;
                PersianCalendar pc = new PersianCalendar();
                var stringBuilder = new StringBuilder();
                var fileName = "ACH" + TxtBic.Text + pc.GetYear(d).ToString("####") + pc.GetMonth(d).ToString("##") + pc.GetDayOfMonth(d).ToString("##") + TxtCycleNumber.Text + TxtFileCounter.Text + ".ICT.GZ.SIG.ENC";

                stringBuilder.Append(@$"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
                                <Document xmlns=""urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01"">
	                                <pacs.008.001.01>
                                        {GetHeader(countTrx)}");


                for (int i = 0; i < TxtNormalCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.NormalIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)]));
                for (int i = 0; i < TxtNormalDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.NormalIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)], _endToEndId));
                    }


                for (int i = 0; i < TxtShaparakCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.NormalIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)], txtShaparakFee.Text, false));
                for (int i = 0; i < TxtShaparakDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.NormalIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)], txtShaparakFee.Text, false));
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)], txtShaparakFee.Text, false, _endToEndId));
                    }


                for (int i = 0; i < txtShZeroFeeCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.NormalIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.NormalIbans[random.Next(Settings.Options.NormalIbans.Length - 1)], "0", false));


                for (int i = 0; i < TxtShaparakRtsCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.RealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.RealTimeSettlementIbans[random.Next(Settings.Options.RealTimeSettlementIbans.Length - 1)], txtShaparakRtsFee.Text, true));
                for (int i = 0; i < TxtShaparakRtsDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.RealTimeSettlementIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.RealTimeSettlementIbans[random.Next(Settings.Options.RealTimeSettlementIbans.Length - 1)], txtShaparakRtsFee.Text, true));
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.RealTimeSettlementIbans[random.Next(Settings.Options.RealTimeSettlementIbans.Length - 1)], txtShaparakRtsFee.Text, true, _endToEndId));
                    }


                for (int i = 0; i < txtShRtsZeroFeeCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.RealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.RealTimeSettlementIbans[random.Next(Settings.Options.RealTimeSettlementIbans.Length - 1)], "0", true));

                for (int i = 0; i < txtNoRstPspCodeCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.RealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.RealTimeSettlementIbans[random.Next(Settings.Options.RealTimeSettlementIbans.Length - 1)], txtShaparakRtsFee.Text, false));


                for (int i = 0; i < TxtBlockCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.BlockIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.BlockIbans[random.Next(Settings.Options.BlockIbans.Length - 1)]));
                for (int i = 0; i < TxtBlockDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.BlockIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.BlockIbans[random.Next(Settings.Options.BlockIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.BlockIbans[random.Next(Settings.Options.BlockIbans.Length - 1)], _endToEndId));
                    }


                for (int i = 0; i < txtClosedIbanCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.ClosedIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.ClosedIbans[random.Next(Settings.Options.ClosedIbans.Length - 1)]));
                for (int i = 0; i < txtClosedIbanDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.ClosedIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.ClosedIbans[random.Next(Settings.Options.ClosedIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.ClosedIbans[random.Next(Settings.Options.ClosedIbans.Length - 1)], _endToEndId));
                    }


                for (int i = 0; i < TxtPodNormalCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodNormalIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodNormalIbans[random.Next(Settings.Options.PodNormalIbans.Length - 1)]));
                for (int i = 0; i < TxtPodNormalDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodNormalIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodNormalIbans[random.Next(Settings.Options.PodNormalIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodNormalIbans[random.Next(Settings.Options.PodNormalIbans.Length - 1)], _endToEndId));
                    }


                for (int i = 0; i < TxtPodRtsCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodRealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.PodRealTimeSettlementIbans[random.Next(Settings.Options.PodRealTimeSettlementIbans.Length - 1)], txtPodRstFee.Text, true));
                for (int i = 0; i < TxtPodRtsDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodRealTimeSettlementIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.PodRealTimeSettlementIbans[random.Next(Settings.Options.PodRealTimeSettlementIbans.Length - 1)], txtPodRstFee.Text, true));
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.PodRealTimeSettlementIbans[random.Next(Settings.Options.PodRealTimeSettlementIbans.Length - 1)], txtPodRstFee.Text, true, _endToEndId));
                    }


                for (int i = 0; i < TxtPodZeroFeeCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodRealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.PodRealTimeSettlementIbans[random.Next(Settings.Options.PodRealTimeSettlementIbans.Length - 1)], "0", true));

                for (int i = 0; i < txtPodNoRstPspCodeCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodRealTimeSettlementIbans.Any())
                        stringBuilder.Append("\n" + GenerateShaparakICT(Settings.Options.PodRealTimeSettlementIbans[random.Next(Settings.Options.PodRealTimeSettlementIbans.Length - 1)], txtPodRstFee.Text, false));


                for (int i = 0; i < TxtPodBlockCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodBlockIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodBlockIbans[random.Next(Settings.Options.PodBlockIbans.Length - 1)]));
                for (int i = 0; i < TxtPodBlockDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodBlockIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodBlockIbans[random.Next(Settings.Options.PodBlockIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodBlockIbans[random.Next(Settings.Options.PodBlockIbans.Length - 1)], _endToEndId));
                    }

                for (int i = 0; i < txtPodCloseCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodCloseIbans.Any())
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodCloseIbans[random.Next(Settings.Options.PodCloseIbans.Length - 1)]));
                for (int i = 0; i < txtPodCloseDuplicateCount.Text.ToSafeInt(); i++)
                    if (Settings.Options.PodCloseIbans.Any())
                    {
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodCloseIbans[random.Next(Settings.Options.PodCloseIbans.Length - 1)]));
                        stringBuilder.Append("\n" + GenerateICT(Settings.Options.PodCloseIbans[random.Next(Settings.Options.PodCloseIbans.Length - 1)], _endToEndId));
                    }


                stringBuilder.Append("\n" + @"</pacs.008.001.01>
                                        </Document>");
                if (!File.Exists(TxtOutPutAddress.Text.Trim('\\').Trim('/') + "\\" + fileName))
                    Directory.CreateDirectory(TxtOutPutAddress.Text.Trim('\\').Trim('/'));
                //File.Create(TxtOutPutAddress.Text.Trim('\\').Trim('/') + "\\" + fileName);
                File.WriteAllText(TxtOutPutAddress.Text.Trim('\\').Trim('/') + "\\" + fileName, stringBuilder.ToString());
             
                if (File.Exists("..\\..\\..\\appsettings.json"))
                    File.WriteAllText("..\\..\\..\\appsettings.json", Settings.Options.ToJson());
                else
                {
                    if (!File.Exists("appsettings.json"))
                        File.Create("appsettings.json");
                    File.WriteAllText("appsettings.json", Settings.Options.ToJson());
                }
             
                MessageBox.Show("عملیات با موفقیت انجام شد");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private string Generate8Digit()
        {
            Settings.Options.Last8digitCounter++;
            if (Settings.Options.Last8digitCounter >= 99999999)
                Settings.Options.Last8digitCounter = 0;

            return Settings.Options.Last8digitCounter.ToString().PadLeft(8, '0');

        }

        private string Generate5Digit()
        {
            Settings.Options.Last5digitCounter++;
            if (Settings.Options.Last5digitCounter >= 99999)
                Settings.Options.Last5digitCounter = 0;

            return Settings.Options.Last8digitCounter.ToString().PadLeft(5, '0');

        }

        private string Generate4Digit()
        {
            Settings.Options.Last4digitCounter++;
            if (Settings.Options.Last4digitCounter >= 9999)
                Settings.Options.Last4digitCounter = 0;

            return Settings.Options.Last8digitCounter.ToString().PadLeft(5, '0');

        }
        private string GetHeader(int trxCount)
        {
            var d = DateTime.Now;
            PersianCalendar pc = new PersianCalendar();

            return $@"<GrpHdr>
						<MsgId>{DateTime.Now.ToString("yyyyMMddHHmmssfff")}</MsgId>
						<CreDtTm>{pc.GetYear(d).ToString("####")}-{pc.GetMonth(d).ToString("##")}-{pc.GetDayOfMonth(d).ToString("##")}T{d.ToString("HH:mm:ss")}</CreDtTm>
						<NbOfTxs>{trxCount}</NbOfTxs>
						<TtlIntrBkSttlmAmt Ccy=""IRR"">{trxCount}</TtlIntrBkSttlmAmt>
						<IntrBkSttlmDt>{pc.GetYear(d).ToString("####")}-{pc.GetMonth(d).ToString("##")}-{pc.GetDayOfMonth(d).ToString("##")}</IntrBkSttlmDt>
						<SttlmInf>
							<SttlmMtd>CLRG</SttlmMtd>
							<ClrSys>
								<ClrSysId>IRR</ClrSysId>
							</ClrSys>
						</SttlmInf>
					</GrpHdr>";
        }
        private string _endToEndId = "";
        private string GenerateICT(string iban, string endToEndId = "")
        {

            PersianCalendar pc = new PersianCalendar();


            var d = DateTime.Now;
            if (endToEndId == "")
                _endToEndId = pc.GetYear(d).ToString("####") + pc.GetMonth(d).ToString("##") + pc.GetDayOfMonth(d).ToString("##") + "0602" + Generate8Digit();

            return $@"<CdtTrfTxInf>
                        <PmtId>
                            <InstrId>EMPTY</InstrId>
                            <EndToEndId>{_endToEndId}</EndToEndId>
                            <TxId>{"MEHR" + pc.GetYear(d).ToString("####") + pc.GetMonth(d).ToString("##") + pc.GetDayOfMonth(d).ToString("##") + Generate5Digit() + ".CT" + Generate5Digit()}</TxId>
                        </PmtId>
                        <PmtTpInf>
                            <SvcLvl>
                                <Cd>SEPA</Cd>
                            </SvcLvl>
                        </PmtTpInf>
                        <IntrBkSttlmAmt Ccy=""IRR"">1</IntrBkSttlmAmt>
                        <ChrgBr>SLEV</ChrgBr>
                        <Dbtr>
                            <Nm>پلاشي*عاطفه*احمد</Nm>
                            <PstlAdr>
                                <AdrLine>7918877826</AdrLine>
                                <Ctry>IR</Ctry>
                            </PstlAdr>
                            <Id>
                                <PrvtId>
                                    <OthrId>
                                        <Id>1950285782-1000001950285782</Id>
                                        <IdTp>B6072056-P02-T1</IdTp>
                                    </OthrId>
                                </PrvtId>
                            </Id>
                        </Dbtr>
                        <DbtrAcct>
                            <Id>
                                <IBAN>IR150600720570013155156001</IBAN>
                            </Id>
                        </DbtrAcct>
                        <DbtrAgt>
                            <FinInstnId>
                                <BIC>{TxtBic.Text}IRTHXXX</BIC>
                            </FinInstnId>
                        </DbtrAgt>
                        <CdtrAgt>
                            <FinInstnId>
                                <BIC>KBIDIRTHXXX</BIC>
                            </FinInstnId>
                        </CdtrAgt>
                        <Cdtr>
                            <Nm>عاطفه پلاشي</Nm>
				            <PstlAdr>
					            <AdrLine>5761983648</AdrLine>
					            <Ctry>IR</Ctry>
				            </PstlAdr>
                            <Id>
                                <PrvtId>
                                    <OthrId>
                                        <Id>EMPTY</Id>
                                        <IdTp>EMPTY</IdTp>
                                    </OthrId>
                                </PrvtId>
                            </Id>
                        </Cdtr>
                        <CdtrAcct>
                            <Id>
                                <IBAN>{iban}</IBAN>
                            </Id>
                        </CdtrAcct>
                        <RmtInf>
                            <Ustrd>DRPA-</Ustrd>
                        </RmtInf>
                    </CdtTrfTxInf>";

            //  yymmdd + iin(3رقم کم ارزش) + نوع واریز(2 عدد) + Trace(6 رقم) Ref.Num(12 رقم) + counter(2 رقم)
        }
        private string GenerateShaparakICT(string iban, string fee, bool rstPspCode, string endToEndId = "")
        {
            var random = new Random();

            PersianCalendar pc = new PersianCalendar();
            string pspCode;
            try
            {
                pspCode = rstPspCode ? Settings.Options.PspCodeRst[random.Next(Settings.Options.PspCodeRst.Length - 1)] :
                    Settings.Options.PspCodeNotRst[random.Next(Settings.Options.PspCodeNotRst.Length - 1)];
            }
            catch
            {
                MessageBox.Show("pspCodes not setted in settings");
                throw;
            }

            var d = DateTime.Now;
            if (endToEndId == "")
                _endToEndId = pc.GetYear(d).ToString("####").TrimStart('1').TrimStart('4')
                    + pc.GetMonth(d).ToString("##")
                    + pc.GetDayOfMonth(d).ToString("##")
                    + pspCode.PadLeft(3, '0')
                    + "01"
                    + Generate8Digit()
                    + Generate8Digit()
                    + Generate4Digit();

            return $@"<CdtTrfTxInf>
			<PmtId>
				<InstrId>EMPTY</InstrId>
				<EndToEndId>{_endToEndId}</EndToEndId>
				<TxId>{"BMJSSHAP" + pc.GetYear(d).ToString("####") + pc.GetMonth(d).ToString("##") + pc.GetDayOfMonth(d).ToString("##") + Generate5Digit() + ".CT" + Generate5Digit()}</TxId>
			</PmtId>
			<PmtTpInf>
				<SvcLvl>
					<Cd>SEPA</Cd>
				</SvcLvl>
			</PmtTpInf>
			<IntrBkSttlmAmt Ccy=""IRR"">1</IntrBkSttlmAmt>
			<ChrgBr>SLEV</ChrgBr>
			<Dbtr>
				<Nm>مرکزشاپرک</Nm>
				<PstlAdr>
					<AdrLine>1547914811</AdrLine>
					<Ctry>IR</Ctry>
				</PstlAdr>
				<Id>
					<PrvtId>
						<OthrId>
							<Id>EMPTY-EMPTY</Id>
							<IdTp>B0000000-P11-T1</IdTp>
						</OthrId>
					</PrvtId>
				</Id>
			</Dbtr>
			<DbtrAcct>
				<Id>
					<IBAN>IR150930000000000001006182</IBAN>
				</Id>
			</DbtrAcct>
			<DbtrAgt>
				<FinInstnId>
					<BIC>BMJSIRTHXXX</BIC>
				</FinInstnId>
			</DbtrAgt>
			<CdtrAgt>
				<FinInstnId>
					<BIC>{TxtBic.Text}IRTHXXX</BIC>
				</FinInstnId>
			</CdtrAgt>
			<Cdtr>
				<Nm>982024022001213-میوه چه کو</Nm>
				<PstlAdr>
					<AdrLine>5761983648</AdrLine>
					<Ctry>IR</Ctry>
				</PstlAdr>
				<Id>
					<PrvtId>
						<OthrId>
							<Id>EMPTY-EMPTY</Id>
							<IdTp>B0000000-P11-T1</IdTp>
						</OthrId>
					</PrvtId>
				</Id>
			</Cdtr>
			<CdtrAcct>
				<Id>
					<IBAN>{iban}</IBAN>
				</Id>
			</CdtrAcct>
			<RmtInf>
				<Ustrd>DRPA-EMPTY*{fee.PadLeft(12, '0')}</Ustrd>
			</RmtInf>
		</CdtTrfTxInf>";


        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Settings.Options.NormalIbans = NormalIbansTxt.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.RealTimeSettlementIbans = RtsIbansTxt.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.BlockIbans = BlockIbanTxt.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.ClosedIbans = txtClosedIBan.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.GateTypes = TxtGateTypes.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.InvalidGateTypes = txtInvalidGateType.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.MerchantIds = txtMerchantIds.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

                Settings.Options.PodNormalIbans = PodIbansTxt.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.PodRealTimeSettlementIbans = podRtsIbansTxt.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.PodBlockIbans = TxtPodBlockIbans.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.PodCloseIbans = txtPodClosedIbans.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.PspCodeRst = txtPspCodeRst.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Settings.Options.PspCodeNotRst = TxtPspCodeNotRst.Text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

                if (File.Exists("..\\..\\..\\appsettings.json"))
                    File.WriteAllText("..\\..\\..\\appsettings.json", Settings.Options.ToJson());
                else
                {
                    if (!File.Exists("appsettings.json"))
                        File.Create("appsettings.json");
                    File.WriteAllText("appsettings.json", Settings.Options.ToJson());
                }
                MessageBox.Show("تغییرات با موفقیت ذخیره شد");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}