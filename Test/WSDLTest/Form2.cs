using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Services.Protocols;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using WSDLTest.SepahWebServiceGate;

namespace WSDLTest
{
    public partial class Form2 : Form
    {
        string str0 = "5c6741da-f0e8-404d-b85b-fae935804ca3", str1 = "", str2 = "", str3 = "", str4 = "", str5 = "", str6 = "", str7 = "", str8 = "", str9 = "", str10 = "", str16 = "", str17 = "";
        private void ChangeCustomerGatePassword_btn_Click(object sender, EventArgs e)
        {
            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();
            try
            {
                var oldPass = "1234";
                var newPass = "456";
                var confirmPass = "456";

                var result = sepahWebServiceGate.changeCustomerConfirmPass(oldPass, newPass, confirmPass);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetCustomerCardList_btn_Click(object sender, EventArgs e)
        {
            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();
            try
            {
                var result = sepahWebServiceGate.getCustomerCardList(str0);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetAccountBalance_btn_Click(object sender, EventArgs e)
        {

            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();

            try
            {
                str1 = "1.10.10209.1";
                var result = sepahWebServiceGate.getAccountBalance(str0, accountType.KOOTAH_MODDAT_ABER_BANK, true, str1);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetCustomerAccount_btn_Click(object sender, EventArgs e)
        {
            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();

            try
            {
                var result = sepahWebServiceGate.getCustomerAccounts(str0);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void InquiryOtherBankIbanInfo_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            str0 = "0c693c41-6144-49ba-8017-32bd132f5ec3";
            str1 = "IR750570020280012854487101";
            str2 = "?";
            try
            {
                var result = service.inquiryOtherBankIbanInfo(str0, str1, str2);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void InquiryPayaSatnaBtn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.inquiryPayaSatna(str0);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void SatnaTransferWithDubing_Btn_Click(object sender, EventArgs e)
        {
            str0 = "39b6cf3d-8954-4755-9cdd-4d134ba09121";
            str1 = "1234669";
            str2 = "11111111";
            str4 = "IR320570000101000000100017";
            str5 = "IR530220170001010000464001";
            str6 = "مرتضي";
            str7 = "سبحاني زاده";
            str8 = "add";
            long9 = 1;
            str10 = "9169614693";
            long11 = 14005302610;
            int12 = 1;
            int13 = 13981127;
            int14 = 1236;
            long15 = 100;
            str16 = "optionalsatna";
            str17 = "?";

            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.transferBySatnaWithDubbing(str0, str1, str2, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, true, str4, str5, str6, str7, str8,
                 long9, true, str10, long11, true, int12, true, int13, int14, long15, true, str16, str17);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TransferByPayaWithDubbing_btn_Click(object sender, EventArgs e)
        {
            //<arg1>12345799</arg1>
            //<arg2>11111111</arg2>
            //<arg3>KOOTAH_MODDAT_ABER_BANK</arg3>
            //<arg4>IR560570020104000010068001</arg4>
            //<arg5>IR490640012398900441090001</arg5>
            //<arg6>مرتضي</arg6>
            //<arg7>سبحاني زاده</arg7>
            //<arg8>add</arg8>
            //<arg9>2457000</arg9>
            //<arg10>9169614693</arg10>
            //<arg11>14005302610</arg11>
            //<arg12>22</arg12>
            //<arg13>13981026</arg13>
            //<arg14>1236</arg14>
            //<arg15>15000</arg15>
            //<arg16>optionalpaya</arg16>
            //<arg17>?</arg17>

            str1 = "12345799";
            str2 = "11111111";
            str3 = "IR490570000101000000100002";
            str4 = "IR760570000101000000100001";
            str5 = "مرتضي";
            str6 = "سبحاني زاده";
            str7 = "add";
            long0 = 2457000;
            str8 = "9169614693";
            long1 = 14005302610;
            int0 = 2;//22;
            int1 = 13981119;
            int2 = 1236;
            long2 = 10;
            str9 = "optionalpaya";
            str10 = "?";


            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.transferByPayaWithDubbing(str0, str1, str2, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK,
                                        true, str3, str4, str5, str6, str7, long0,
                                        true, str8, long1, true, int0, true, int1, int2, long2, true, str9, str10);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TransferInternalSepahAccountsWithDubbing_btn_Click(object sender, EventArgs e)
        {
            //<arg1>1234567195</arg1>
            //<arg2>11111111</arg2>
            //<arg3>KOOTAH_MODDAT_ABER_BANK</arg3>
            //<arg4>1.20.10017.4</arg4>
            //<arg5>KOOTAH_MODDAT_ABER_BANK</arg5>
            //<arg6>201.40.10068.1</arg6>
            //<arg7>13981017</arg7>
            //<arg8>1052</arg8>
            //<arg9>10000</arg9>
            //<arg10>transferinternalsepah</arg10>
            //<arg11>?</arg11>
            str1 = "1234567195";
            str2 = "11111111";
            str3 = "1.20.10017.4";
            str4 = "201.40.10068.1";
            int0 = 13981121;
            int1 = 1052;
            long0 = 10000;
            str5 = "transferinternalsepah";
            str6 = "?";



            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.transferInternalSepahAccountsWithDubbing(str0, str1, str2, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, true, str3, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, true
                                        , str4, int0, int1, long0, true, str5, str6);
                MessageBox.Show(result.ToJson());

            }
            catch (SoapException ex)
            {

            }
            catch (Exception ex)
            {
                if (ex.Message.ToLower() == "general.exceptions.globalexception")
                {

                }
                MessageBox.Show(ex.Message);
            }
        }

        private void TransferSatna_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.transferBySatna(str0, str1, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, bool0, str2, str3, str4, str5, str6, long0,
                                        bool1, str7, long1, bool2, int0, bool3, int1, int2, long2, bool4, str8, str9);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TransferSepahAccount_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            str0 = "a76f7da9-f087-4a5a-882e-bf43bd3acfa2";
            str1 = "218992688";
            bool0 = true;
            str3 = "1068302169402";
            str5 = "1340285901";
            int6 = 13981017;
            int7 = 1052;
            long8 = 10000;
            str9 = "transferinternalsepah";
            str10 = "";
            try
            {
                var result = service.transferInternalSepahAccounts(str0, str1, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, bool0, str3,
                                        SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, bool0, str5, int6, int7, long8, bool0, str9, str10);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetCardBalance_btn_Click(object sender, EventArgs e)
        {
            str0 = "3f22014e-5d45-4763-9f93-3d88e3d9717a";
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str1 = "5022291000000487";
                var result = service.getCardBalance(str0, str1);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       


       

        public T XmlDeserialize<T>(string xmlString)
        {
            var reader = new XmlTextReader(new StringReader(xmlString));
            var serializer = new XmlSerializer(typeof(T));
            var serializedResult = (T)serializer.Deserialize(reader);
            return serializedResult;
        }

        private void GetAccountTransactionByCount_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            str0 = "a76f7da9-f087-4a5a-882e-bf43bd3acfa2";
            bool0 = true;
            str2 = "1.10.6364.1";
            str3 = "20";
            try
            {
                var result = service.getAccountTransactionByCount(str0, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, bool0, str2, str3);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetCustomerCardListRequest_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.getCustomerCardList(str0);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            var service = new SepahWebServiceGate.SepahWebServiceGate();
            str0 = "10068";
            str1 = "10067";
            str2 = "5022291000001402";
            try
            {
                var result = service.login(str0, str1);
                str0 = result.sessionId;


                var result1 = service.getCardBalance(str0, str2);
                MessageBox.Show(result1.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            str0 = "10068";
            str1 = "10067";
            str2 = "5022291000001402";
            try
            {
                var result = service.login(str0, str1);
                str0 = result.sessionId;


                var result1 = service.getCardBalance(str0, str2);
                MessageBox.Show(result1.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TransferAccountToCard_Click(object sender, EventArgs e)
        {

            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str0 = "";
                str1 = "";
                str3 = "";
                str4 = "";
                int5 = 0;
                int6 = 0;
                long7 = 0;
                str8 = "";
                str9 = "";

                var result = sepahFinancialWebServiceGate.transferSepahAccountToSepahCard(str0, str1, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, true, str3, str4, int5, int6, long7, true, str8, str9);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void TransferAccountToCardWithDubbing_click(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str0 = "";
                str1 = "";
                str2 = "";
                str4 = "";
                str5 = "";
                int6 = 0;
                int7 = 0;
                long8 = 0;
                str9 = "";
                str10 = "";

                var result = sepahFinancialWebServiceGate.transferSepahAccountToSepahCardWithDubbing(str0, str1, str2, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, true, str4, str5, int6, int7, long8, true, str9, str10);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BillPaymentWithSepahCard(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str0 = "";
                str1 = "";
                str2 = "";
                long3 = 0;
                str4 = "";
                str5 = "";

                var result = sepahFinancialWebServiceGate.billPaymentWithSepahCard(str0, str1, str2, long3, true, str4, str5);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BillPaymentWithSepahAccount(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str0 = "";
                str1 = "";
                str3 = "";
                long4 = 0;
                str5 = "";
                str6 = "";

                var result = sepahFinancialWebServiceGate.billPaymentWithSepahAccount(str0, str1, SepahFinancialWebServiceGate.accountType.ABER_BANK_TALAEI, true, str3, long4, true, str5, str6);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void GetCardInfo_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahWebServiceGate.SepahWebServiceGate();
            str0 = "10068";
            str1 = "10068";
            str2 = "5022291000001402";
            try
            {
                var result = service.login(str0, str1);
                str0 = result.sessionId;
                var result1 = service.getCardInfo(str0, str2);
                MessageBox.Show(result1.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Btn_getAccountInfo_Click(object sender, EventArgs e)
        {
            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();
            str0 = "b2823d18-05a6-4c59-b935-fbfbe3c01753";
            str1 = "323.40.10017.1";
            try
            {
                var result = sepahWebServiceGate.getAccountInfo(str0, str1);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Btn_inquiryPaidBill_Click(object sender, EventArgs e)
        {
            SepahWebServiceGate.SepahWebServiceGate sepahWebServiceGate = new SepahWebServiceGate.SepahWebServiceGate();

            str0 = "b2823d18-05a6-4c59-b935-fbfbe3c01753";
            //BillId
            str1 = "9491302904126";
            //PaymentId
            str2 = "33870540";
            try
            {

                var result = sepahWebServiceGate.inquiryPaidBill(str0, str1, str2);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Login_Btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            str0 = "292241641";
            str1 = "292241641";
            try
            {
                var result = service.login(str0, str1);
                str0 = result.sessionId;
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = service.logout(str0);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetCustomerAccountFinancial_btn_Click(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                var result = sepahFinancialWebServiceGate.getCustomerAccounts(str0);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void GetAccountBalanceFinancial_btn_Click(object sender, EventArgs e)
        {

            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            try
            {
                str1 = "1.10.10209.1";
                var result = sepahFinancialWebServiceGate.getAccountBalance(str0, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, true, str1);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private void GetTransactionBySpecialNumber_btn_Click(object sender, EventArgs e)
        {
            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            bool0 = true;
            str2 = "1.50.10010.1";
            str3 = "1002/40407/18";
            str4 = "13980101";
            str5 = "13980913";


            try
            {
                var result = service.getTransactionBySpecialNumber(str0, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, bool0, str2, str3, str4, str5);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        int int0 = 0, int1 = 0, int2 = 0, int3 = 0, int4 = 0, int5 = 0, int6 = 0, int7 = 0, int8 = 0, int9 = 0, int10 = 0, int12 = 0, int13 = 0, int14 = 0;
        long long0 = 0, long1 = 0, long2 = 0, long3 = 0, long4 = 0, long5 = 0, long6 = 0, long7 = 0, long8 = 0, long9 = 0, long10 = 0, long11 = 0, long15 = 0;
        bool bool0 = false, bool1 = false, bool2 = false, bool3 = false, bool4 = false;

        private void ChangeEsbPass_btn_Click(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();

            try
            {
                var result = sepahFinancialWebServiceGate.changeCustomerGatePassword(str0, str1, str2);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }



        private void PayaTransferMoney_Click(object sender, EventArgs e)
        {
            SepahFinancialWebServiceGate.SepahFinancialWebServiceGate sepahFinancialWebServiceGate = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();


            str1 = "218992688";//"11111111";
            bool0 = true;
            str2 = "IR490570000101000000100002";//"1.20.10017.4";
            str3 = "IR610570000105000002010001";
            str4 = "مارال";
            str5 = "خجسته";
            str6 = "add";
            long0 = 2457000;
            bool1 = true;
            str7 = "9169614693";
            long1 = 14005302610;
            bool2 = true;
            int0 = 2;
            bool3 = true;
            int1 = 13981121;
            int2 = 1453;
            long2 = 20;
            bool4 = true;
            str8 = "optionalDescriptionpaya";
            str9 = "masali";


            try
            {
                var result = sepahFinancialWebServiceGate.transferByPaya(str0, str1, SepahFinancialWebServiceGate.accountType.KOOTAH_MODDAT_ABER_BANK, bool0,
                                str2, str3, str4, str5, str6, long0, bool1, str7, long1, bool2, int0, bool3, int1, int2, long2, bool4, str8, str9);
                MessageBox.Show(result.ToJson());


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public Form2()
        {
            InitializeComponent();

            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
            //var F1 = new Form1();
            //F1.ShowDialog();

        }

        private void GetStatementByDate_btn_Click(object sender, EventArgs e)
        {
            //            var service = new SepahFinancialWebServiceGate.SepahFinancialWebServiceGate();
            var service = new SepahWebServiceGate.SepahWebServiceGate();
            str0 = "75876c2a-0446-4f1a-8fab-62391986a686";
            str1 = "151200000100017";
            int0 = 13990422;
            int1 = 13990423;

            try
            {
                //var result = service.getAccountTransactionByDateToDate(str0, SepahFinancialWebServiceGate.accountType.JARI_TALAEI, true, str1, int0, true, int1, true);
                var result = service.getAccountTransactionByDateToDate(str0, SepahWebServiceGate.accountType.JARI_TALAEI, true, str1, int0, true, int1, true);
                MessageBox.Show(result.ToJson());

            }
           
            catch (SoapException ex)
            {
                
                if (ex.Message.ToLower() == "general.exceptions.globalexception")
                {
                   // var a=XDocument.Parse(ex.Detail.InnerXml).DescendantNodes("GlobalException").Select(s=>new{})
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
    }


    [XmlRoot(ElementName = "GlobalException", Namespace = "http://ws.sepah.com/")]
    public class GlobalException
    {
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "errorCode")]
        public string ErrorCode { get; set; }
        [XmlElement(ElementName = "exceptionDate")]
        public string ExceptionDate { get; set; }
        [XmlElement(ElementName = "exceptionTime")]
        public string ExceptionTime { get; set; }
        [XmlElement(ElementName = "exceptionType")]
        public string ExceptionType { get; set; }
        [XmlElement(ElementName = "refId")]
        public string RefId { get; set; }
        [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns0 { get; set; }
    }
}
