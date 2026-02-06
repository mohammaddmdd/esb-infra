using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using System.Data;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
using DateTime = System.DateTime;
using Exception = System.Exception;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.GetCardInformation.Start.Shared;
using Fanap.IPG.Common.Exceptions;

namespace Mediator.Shaparak.GetCardInformation.Start.Helpers
{
    public static class Utility
    {
        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();

        public static string ToSHA256(string src)
        {
            byte[] pass = Encoding.UTF8.GetBytes(src);
            var encoder = new SHA256CryptoServiceProvider();
            byte[] result = encoder.ComputeHash(pass);
            string dest = Cryptography.ByteArrayToHexString(result);
            encoder.Clear();
            return dest;
        }

        public static string ToHash256(this string cardNumber)
        {
            string result = string.Empty;

            try
            {
                result = ToSHA256(cardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, ex.Message);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }
            return result;
        }

        public static DateTime ToEnDate(string value)
        {
            try
            {
                int temp2 = 0, tempindex = 0;
                int year = int.Parse(value.Substring(0, temp2 = value.IndexOf("/", 0)));
                tempindex = temp2 + 1;
                int month =
                    int.Parse(value.Substring(tempindex, (temp2 = value.IndexOf("/", tempindex)) - tempindex));
                tempindex = temp2 + 1;
                int day = int.Parse(value.Substring(tempindex, value.Length - tempindex));
                return _persianAssistante.ToDateTime(year, month, day, 0, 0, 0, 0);
            }
            catch (Exception ex)
            {
                return DateTime.MinValue;
            }
        }

        public static string ToFaDate(DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
            }
            return result;
        }

        public static string ToFaDateTime(this DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetYear(dt).ToString("000#") + "/";
                result += _persianAssistante.GetMonth(dt).ToString("0#") + "/";
                result += _persianAssistante.GetDayOfMonth(dt).ToString("0#");
                result += " ";
                result += _persianAssistante.GetHour(dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute(dt).ToString("0#") + ":";
                result += _persianAssistante.GetSecond(dt).ToString("0#");

            }
            return result;
        }

        public static string GetPersianDay(int day)
        {
            try
            {
                string[] dayName = new string[7]
                                        {
                                            "یک شنبه", "دوشنبه", "سه شنبه",
                                            "چهارشنبه", "پنج شنبه", "جمعه",
                                            "شنبه"
                                        };
                return dayName[day];
            }
            catch (IndexOutOfRangeException ex)
            {
                StaticLogger.Logger.Error(ex, "Get Persian Day Function");
                return "";
            }
        }

        public static string ToFaTime(this DateTime dt)
        {
            string result = "";
            if (!dt.Equals(DateTime.MinValue))
            {
                result += _persianAssistante.GetHour(dt).ToString("0#") + ":";
                result += _persianAssistante.GetMinute(dt).ToString("0#") + ":";
                result += _persianAssistante.GetSecond(dt).ToString("0#");

            }
            return result;
        }

        public static string ShowLTR(string value)
        {
            return "<span dir=\"ltr\">" + value + "</span>";
        }                

        public static string SignData(string data, string keyContainerName)
        {
            CspParameters cs = new CspParameters();
            cs.KeyContainerName = keyContainerName;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            byte[] signMain = rsa.SignData(Encoding.UTF8.GetBytes(data), new SHA1CryptoServiceProvider());
            string sign = Convert.ToBase64String(signMain);
            return sign;
        }        

        public static string GetSectionValue(string sectionName, string key)
        {
            NameValueCollection collection = (NameValueCollection)System.Configuration.ConfigurationManager.GetSection(sectionName);
            return collection[key];
        }

        public static bool IsValidSection(string sectionName)
        {
            NameValueCollection collection = (NameValueCollection)System.Configuration.ConfigurationManager.GetSection(sectionName);
            if (collection == null) return false;
            return true;
        }

        public static long GetSwitchTerminalType(ModernTerminal modernTerminal)
        {
            SwitchTerminalType terminalType = SwitchTerminalType.Internet;
            switch (modernTerminal)
            {
                case ModernTerminal.Internet:
                case ModernTerminal.ESB:
                case ModernTerminal.Pod:
                case ModernTerminal.PayPal:
                case ModernTerminal.PayPalTV:
                case ModernTerminal.Internal:
                case ModernTerminal.MobileWAP:
                case ModernTerminal.MobileBankGPRS:
                case ModernTerminal.MobileGPRS:
                case ModernTerminal.PayMakers:
                case ModernTerminal.Kiosk:
                case ModernTerminal.EpayPayPal:
                case ModernTerminal.InternetBank:
                case ModernTerminal.Finix:
                    terminalType = SwitchTerminalType.Internet;
                    break;
                case ModernTerminal.Mobile:
                case ModernTerminal.MobileBank:
                case ModernTerminal.MobileBankSMS:
                case ModernTerminal.MobileSMS:
                case ModernTerminal.USSD:
                case ModernTerminal.PayPalSMS:
                case ModernTerminal.PayPalUSSD:
                    terminalType = SwitchTerminalType.Mobile;
                    break;
                case ModernTerminal.ATM:
                    terminalType = SwitchTerminalType.ATM;
                    break;
                case ModernTerminal.PinPad:
                    terminalType = SwitchTerminalType.PinPad;
                    break;
                case ModernTerminal.Pos:
                    terminalType = SwitchTerminalType.Pos;
                    break;
                case ModernTerminal.Telephone:
                case ModernTerminal.PayPalTelephone:
                    terminalType = SwitchTerminalType.Telephone;
                    break;
                case ModernTerminal.KioskCard:
                    terminalType = SwitchTerminalType.KioskCard;
                    break;

                default:
                    StaticLogger.Logger.Error(string.Format("{0} ---> Terminal: {1} doesnt exist", MethodBase.GetCurrentMethod().Name, modernTerminal));
                    break;
            }
            return (long)terminalType;
        }

        public static int GetOriginalTerminalType(ModernTerminal modernTerminal)
        {
            SwitchTerminalType terminalType = SwitchTerminalType.Internet;
            switch (modernTerminal)
            {

                case ModernTerminal.Unknown:
                    terminalType = SwitchTerminalType.Unknown;
                    break;
                case ModernTerminal.ESB:
                case ModernTerminal.PayMakers:
                case ModernTerminal.Pod:
                case ModernTerminal.Internal:
                case ModernTerminal.Internet:
                    terminalType = SwitchTerminalType.Internet;
                    break;
                case ModernTerminal.Telephone:
                    terminalType = SwitchTerminalType.Telephone;
                    break;
                case ModernTerminal.Mobile:
                    terminalType = SwitchTerminalType.Mobile;
                    break;
                case ModernTerminal.MobileWAP:
                    terminalType = SwitchTerminalType.MobileWAP;
                    break;
                case ModernTerminal.MobileSMS:
                    terminalType = SwitchTerminalType.MobileSMS;
                    break;
                case ModernTerminal.MobileBank:
                    terminalType = SwitchTerminalType.MobileBank;
                    break;
                case ModernTerminal.MobileBankSMS:
                    terminalType = SwitchTerminalType.MobileBankSMS;
                    break;
                case ModernTerminal.MobileGPRS:
                    terminalType = SwitchTerminalType.MobileGPRS;
                    break;
                case ModernTerminal.MobileBankGPRS:
                    terminalType = SwitchTerminalType.MobileBankGPRS;
                    break;
                case ModernTerminal.Kiosk:
                    terminalType = SwitchTerminalType.Kiosk;
                    break;
                case ModernTerminal.Pos:
                    terminalType = SwitchTerminalType.Pos;
                    break;
                case ModernTerminal.PinPad:
                    terminalType = SwitchTerminalType.PinPad;
                    break;
                case ModernTerminal.ATM:
                    terminalType = SwitchTerminalType.ATM;
                    break;
                case ModernTerminal.KioskCard:
                    terminalType = SwitchTerminalType.KioskCard;
                    break;
                case ModernTerminal.USSD:
                    terminalType = SwitchTerminalType.USSD;
                    break;
                case ModernTerminal.PayPal:
                    terminalType = SwitchTerminalType.PayPal;
                    break;
                case ModernTerminal.PayPalTelephone:
                    terminalType = SwitchTerminalType.PayPalTelephone;
                    break;
                case ModernTerminal.EpayPayPal:
                    terminalType = SwitchTerminalType.EpayPayPal;
                    break;
                case ModernTerminal.PayPalSMS:
                    terminalType = SwitchTerminalType.PayPalSMS;
                    break;
                case ModernTerminal.PayPalUSSD:
                    terminalType = SwitchTerminalType.PayPalUSSD;
                    break;
                case ModernTerminal.PayPalTV:
                    terminalType = SwitchTerminalType.PayPalTV;
                    break;
                case ModernTerminal.InternetBank:
                    terminalType = SwitchTerminalType.InternetBank;
                    break;
                case ModernTerminal.Finix:
                    terminalType = SwitchTerminalType.Internet;
                    break;
                default:
                    StaticLogger.Logger.Error(string.Format("{0} ---> Terminal: {1} doesnt exist", MethodBase.GetCurrentMethod().Name, modernTerminal));
                    break;
            }
            return (int)terminalType;
        }

        public static long GetBillCost(string paymentID)
        {
            return long.Parse(paymentID.Substring(0, paymentID.Length - 5) + "000");
        }
        
        public static decimal GetAmountFromPayID(string payID)
        {
            decimal amount = 0;
            try
            {
                amount = decimal.Parse(payID.Substring(0, payID.Length - 5) + "000");
            }
            catch (Exception ex)
            {
                ex.Data.Add("payID", payID);
                amount = 0;
                StaticLogger.Logger.Error(ex, "GetAmountFromPayID");
            }
            return amount;
        }

        private static Random _rnd = new Random();

        public static string GenerateCode(string allCharacters, int codeLength)
        {
            string code = "";
            char[] codeChar = allCharacters.ToCharArray();
            int maxNum = codeChar.Length;
            for (int i = 0; i < codeLength; i++)
                code += codeChar[_rnd.Next(maxNum - 1)];
            return code;
        }        

        public static bool IsValidClientIP(this string clientIP)
        {
            if (string.IsNullOrEmpty(clientIP) || clientIP.Length < 7 || clientIP.Length > 15)
                return false;
            return IsValidIP(clientIP) || IsValidMobile(clientIP) || IsValidTV(clientIP);
        }

        public static bool IsValidMobile(string mobileNumber)
        {
            if (string.IsNullOrEmpty(mobileNumber))
                return false;
            if (mobileNumber.Length < 10)
                return false;
            // it support 9121234567 and 989121234567
            Regex regex = new Regex(@"\d{10,12}$");
            return regex.IsMatch(mobileNumber);
        }

        public static bool IsValidIP(string ip)
        {
            string pattern = @"^([1-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])(\.([0-9]|[1-9][0-9]|1[0-9][0-9]|2[0-4][0-9]|25[0-5])){3}$";
            Regex reg = new Regex(pattern, RegexOptions.Singleline | RegexOptions.ExplicitCapture);
            return reg.IsMatch(ip);
        }

        public static bool IsValidTV(string tvId)
        {
            string pattern = "([A-Za-z0-9]{12})([0-9]{0,3})";
            Regex reg = new Regex(pattern, RegexOptions.Singleline | RegexOptions.ExplicitCapture);
            return reg.IsMatch(tvId);
        }

        public static bool IsDecimal(object obj)
        {
            decimal d;
            return obj != null && decimal.TryParse(obj.ToString(), out d);
        }        

        public static string GetEnumCode(this Enum en)
        {
            return Convert.ToString(Convert.ToInt32(en));
        }

        public static int GetEnumNum(this Enum en)
        {
            return Convert.ToInt32(en);
        }                

        public static bool CheckDigitVerification(string value)
        {
            char[] valueArray = value.ToCharArray();
            int checkDigit = valueArray[valueArray.Length - 1] - '0';
            int temp = 2;
            int calcCD = 0;
            for (int i = valueArray.Length - 2; i >= 0; i--)
            {
                calcCD += temp * (valueArray[i] - '0');
                temp++;
                if (temp == 8)
                    temp = 2;
            }
            calcCD %= 11;
            if (calcCD < 2)
                calcCD = 0;
            else
                calcCD = 11 - calcCD;
            return calcCD == checkDigit;
        }

        public static int GetCheckDigit(string value)
        {
            char[] valueArray = value.ToCharArray();
            //int checkDigit = (valueArray[valueArray.Length - 1] - '0');
            int temp = 2;
            int calcCD = 0;
            for (int i = valueArray.Length - 1; i >= 0; i--)
            {
                calcCD += temp * (valueArray[i] - '0');
                temp++;
                if (temp == 8)
                    temp = 2;
            }
            calcCD %= 11;
            if (calcCD < 2)
                calcCD = 0;
            else
                calcCD = 11 - calcCD;
            return calcCD;
        }

        public static string RsaEncrypt(string plainText, string publicKey)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(publicKey);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = rsa.Encrypt(plainBytes, false);
            string encryptedHexText = Cryptography.ByteArrayToHexString(encryptedBytes);
            return encryptedHexText;
        }

        public static string RsaDecrypt(string encryptedHexText, string keyContainerName)
        {
            CspParameters cs = new CspParameters { KeyContainerName = keyContainerName };
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(cs);
            byte[] decryptedBytes = rsa.Decrypt(Cryptography.HexStringToByteArray(encryptedHexText), false);
            string decryptedText = Encoding.UTF8.GetString(decryptedBytes);
            return decryptedText;
        }

        public static string GetBillId(string companyCode, string udBillKind)
        {
            string billId = "12345678" + companyCode + udBillKind;
            billId += GetCheckDigit(billId);
            return billId;

        }

        public static string GetPaymentId(string amount, string billID)
        {
            string payId = amount.Substring(0, amount.Length - 3) + "102";// 1 year code,02 period code
            payId += GetCheckDigit(payId);
            payId += GetCheckDigit(billID + payId);
            return payId;
        }

        public static string GetResultCode(ResultCode resultCode)
        {
            string result = "";
            if (resultCode != ResultCode.All)
                result = ((int)resultCode).ToString();
            return result;
        }

        public static string GetSettleState(SettleState settleState)
        {
            var result = "";
            if (settleState != SettleState.All)
                result = ((int)settleState).ToString();
            return result;
        }        

        public static string GetMachineIp()
        {
            string result = string.Empty;
            StaticLogger.Logger.Information("start GetMachineIp");
            try
            {
                var hostName = Dns.GetHostName();
                var ipHostEntry = Dns.GetHostEntry(hostName);
                var ipAddressOfMachine = ipHostEntry.AddressList.FirstOrDefault(addressListItem => addressListItem.AddressFamily == AddressFamily.InterNetwork);
                result = ipAddressOfMachine.ToSafeString();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "Error on GetMachineIp");
            }
            StaticLogger.Logger.Information("finish GetMachineIp");
            return result;
        }        

        public static bool IsValidAction(int action)
        {
            if (action != (int)MessageCode.EPayment && action != (int)MessageCode.BillPayment
                                                    && action != (int)MessageCode.ChargeCard
                                                    && action != (int)MessageCode.MCITopup)
                return false;
            return true;
        }                

        public static bool IsReversibleMessage(MessageCode messageCode)
        {
            bool result = true;
            switch (messageCode)
            {
                case MessageCode.CardInformation:
                case MessageCode.GetBalance:
                case MessageCode.GetStatement:
                case MessageCode.GetSubAccount:
                case MessageCode.AccountInformation:
                case MessageCode.OnlineBillTracking:
                case MessageCode.CardAuthenticate:
                case MessageCode.PrepareOnlineBill:
                case MessageCode.Confirmation:
                    result = false;
                    break;
            }
            return result;
        }

        public static DataTable Take(this DataTable input, int count)
        {
            DataTable result = input.Clone();

            for (int i = 0; i <= count - 1; i++)
            {
                if (i == input.Rows.Count) break;
                result.Rows.Add(input.Rows[i].ItemArray);
                if (i == count - 1) break;
            }

            return result;
        }                      

        public static bool PingUrl(string url)
        {
            StaticLogger.Logger.Information($"Start GetCurrentHttpStatus url :{url} ");
            //in local environment due to firewall exceptions pinging will not work
            try
            {
                StaticLogger.Logger.Information($"start GetCurrentHttpStatus url:{url}");
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);// like => http://10.20.10.23:9999/UtilityService.asmx
                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                    return true;
                return false;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"Finish GetCurrentHttpStatus url :{url} ");
                return false;
            }
        }        
    }    
}
