using System;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Linq;
using Fanap.IPG.Common.Exceptions;
using IPG.CommonLibrary;
using System.Collections.Specialized;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
using Fanap.IPG.Common;
using Fanap.IPG.Common.InfoObject;
using Fanap.IPG.Common.IPGApplication;
using DateTime = System.DateTime;
using Exception = System.Exception;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.IPG.Shareds;

namespace IPG.Gateway
{
    public static class Utility
    {
        private static readonly PersianCalendar _persianAssistante = new PersianCalendar();
        private static IGatewaySetting Settings => SettingsManagement.GetSettings<IGatewaySetting>();

        public static bool ValidatePassword(string input, out string ErrorMessage)
        {
            ErrorMessage = "<ul align=\"right\" class=\"attention\">";

            try
            {
                bool hasSecurePassMadule = Settings.SecurePassword;
                string securePassSteps = Settings.SecurePasswordSteps;

                if (string.IsNullOrEmpty(input) || input.Trim() == "")
                    ErrorMessage = "<li>رمز عبور نمی تواند خالی باشد.</li>";

                var hasNumber = new Regex(@"[0-9]+");
                var hasUpperChar = new Regex(@"[A-Z]+");
                var hasMiniMaxChars = new Regex(@"^.{8,50}$");
                var hasLowerChar = new Regex(@"[a-z]+");
                var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

                if (hasSecurePassMadule)
                {
                    if (!hasLowerChar.IsMatch(input) && securePassSteps.Contains("hasLowerChar"))
                        ErrorMessage += "<li>رمز عبور می بایست حداقل شامل یک حرف کوچک باشد</li>";
                    if (!hasUpperChar.IsMatch(input) && securePassSteps.Contains("hasUpperChar"))
                        ErrorMessage += "<li>رمز عبور می بایست حداقل شامل یک حرف بزرگ باشد</li>";
                    if (!hasMiniMaxChars.IsMatch(input) && securePassSteps.Contains("hasMiniMaxChars"))
                        ErrorMessage += "<li>رمز عبور می بایست شامل حداقل 8 و حداکثر 50 کاراکتر باشد</li>";
                    if (!hasNumber.IsMatch(input) && securePassSteps.Contains("hasNumber"))
                        ErrorMessage += "<li>رمز عبور می بایست حداقل شامل یک عدد باشد</li>";
                    if (!hasSymbols.IsMatch(input) && securePassSteps.Contains("hasSymbols"))
                        ErrorMessage += "<li>رمز عبور می بایست شامل علائم باشد (مانند: !%^&*)</li>";
                }
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "ValidatePassword Function");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "ValidatePassword Function Data is");
            }

            if (ErrorMessage == "<ul align=\"right\" class=\"attention\">")
                return true;
            else
                return false;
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


        public static bool CheckCardNumber(string cardNumber)
        {
            var regex = new Regex(@"^(\d{16})$");
            if (cardNumber == "" || !regex.IsMatch(cardNumber))
                return false;
            if (GetBank(cardNumber.Substring(0, 6)) == null)
                return false;
            return true;
        }

        public static bool CheckTranck2(string track2)
        {
            try
            {
                if (!track2.Contains('=')) throw new LocalException("Incorrect track2", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
                string[] trck2 = track2.ToSafeString().Split('=');
                if (!CheckCardNumber(trck2[0])) throw new LocalException("CardNumber is wrong", MessageText.INVALID_CARD_INFORMATION, MessageResult.IncorrectCardNumber);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "CheckTrak2 Function");
                throw;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "checkTrack2");
                return false;
            }
            return true;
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

        public static string GetBank(string bankKey)
        {
            return BanksManagement.GetBankByBin(bankKey.ToSafeInt())?.Name;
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
            return long.Parse((paymentID.Substring(0, paymentID.Length - 5) + "000"));
        }

        public static string FilterString(string str)
        {
            Hashtable charMap = new Hashtable();
            string[] extraWords = Settings.ExtraWords.ToSafeString().Split(',');
            charMap.Add('\u064A', '\u06CC');// ي ی
            charMap.Add('\u0643', '\u06A9');// ك ک 

            charMap.Add('\u0620', '\u06CC');// 	ی ساکن دار  
            charMap.Add('\u0621', "");// 	ء  
            charMap.Add('\u0622', '\u0627');// 	آ ا  
            charMap.Add('\u0623', '\u0627');// 	أ ا  
            charMap.Add('\u0624', '\u0648');// 	ؤ و
            charMap.Add('\u0625', '\u0627');// 	إ ا
            charMap.Add('\u0626', '\u06CC');// 	ئ ی
            charMap.Add('\u0629', '\u0647');// 	ة ه

            charMap.Add('\u0649', '\u06CC');// 	ئ ی   Arabic Letter Alef Maksura
            charMap.Add('\u0671', '\u0627');// 	ٱ ا   Arabic Letter Alef Wasla
            charMap.Add('\u0672', '\u0627');// 	ٲ    ا   Arabic Letter Alef with wavy hamza above
            charMap.Add('\u0673', '\u0627');// 	ٳ    ا   Arabic Letter Alef with wavy hamza below
            charMap.Add('\u0674', '\u0627');// 	ٴ ا   Arabic Letter High Hamza
            charMap.Add('\u0675', '\u0627');// 	ٵ    ا   Arabic Letter High Hamza Alef
            charMap.Add('\u0676', '\u0648');// 	ٶ    و   Arabic Letter High Hamza Waw
            charMap.Add('\u0677', '\u0648');// 	ٷ    و   Arabic Letter High Hamza Yeh
            charMap.Add('\u0678', '\u06CC');// 	ٸ   ی  Arabic Letter High Hamza Yeh
            charMap.Add('\u06C0', '\u0647');// 	ۀ   ه   Arabic Letter Heh with Yeh above
            charMap.Add('\u06C1', '\u0647');// 	ہ   ه   Arabic Letter Heh Goal
            charMap.Add('\u06C2', '\u0647');// 	ۂ   ه   Arabic Letter Heh Goal with hamza above
            charMap.Add('\u06C3', '\u0647');// 	ۃ   ه   Arabic Letter Teh Marbuta Goal
            charMap.Add('\u06CA', '\u0648');// 	ۊ   و   Arabic Letter Waw with two dots above
            charMap.Add('\u06CB', '\u0648');// 	ۋ   و   Arabic Letter Ve
            charMap.Add('\u06CD', '\u06CC');//  ۍ ی  Arabic Letter Yeh with tail
            charMap.Add('\u06CE', '\u06CC');//  ێ ی  Arabic Letter Yeh with small V
            charMap.Add('\u06CF', '\u0648');//  ۏ   و  Arabic Letter Waw with dot above
            charMap.Add('\u06D0', '\u06CC');//  ې ی  Arabic Letter E
            charMap.Add('\u06D1', '\u06CC');//  ۑ ی  Arabic Letter Yeh with three dots belowg

            charMap.Add('\u064B', "");//   ً fatHatayn 
            charMap.Add('\u064C', "");//   ٌ Dammatayn
            charMap.Add('\u064D', "");//   ٍ kasratayn
            charMap.Add('\u064E', "");//   َ fatHa
            charMap.Add('\u064F', "");//   ُ Damma
            charMap.Add('\u0650', "");//   ِ kasra
            charMap.Add('\u0651', "");//   ّ shaddah
            charMap.Add('\u0652', "");// sukuun

            charMap.Add('-', "");//- space
            charMap.Add(' ', "");//- space
            char[] charArray = str.ToCharArray();
            foreach (var character in charMap.Keys)
            {
                str = str.Replace(character.ToString(), charMap[character].ToString());
                for (int i = 0; i < extraWords.Count(); i++)
                {
                    extraWords[i] = extraWords[i].Replace(character.ToString(), charMap[character].ToString());
                }
            }
            foreach (string extraWord in extraWords)
            {
                str = str.Replace(extraWord, "");
            }
            return str.Trim();
        }

        public static decimal GetAmountFromPayID(string payID)
        {
            decimal amount = 0;
            try
            {
                amount = Decimal.Parse(payID.Substring(0, payID.Length - 5) + "000");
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

        public static bool IsShetabCard(this string cardNumber, DispatcherMessage dispatcherMessage)
        {
            var cardBin = cardNumber.Substring(0, 6);
            var edqamBins = dispatcherMessage.ApiOptions[SettingConst.EdqamBins]?.SplitString(",");
            if (cardBin == dispatcherMessage.ApiOptions[SettingConst.FirstBin] || cardBin == dispatcherMessage.ApiOptions[SettingConst.SecondBin] || (edqamBins != null && edqamBins.Any(x => x == cardBin)))
                return false;
            return true;
        }

        public static bool IsNotReversibleByConfig(int? kind)
        {
            if (kind == null) return false;

            var trxKinds = Settings.NotReversibleTrx.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (trxKinds != null && trxKinds.Any() && trxKinds.Any(x => x == kind.ToSafeString()))
                return true;

            return false;
        }

        public static bool IsValidClientIP(this string clientIP)
        {
            if (string.IsNullOrEmpty(clientIP) || clientIP.Length < 7 || clientIP.Length > 15)
                return false;
            return (IsValidIP(clientIP) || IsValidMobile(clientIP) || IsValidTV(clientIP));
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
            return (obj != null) && (decimal.TryParse(obj.ToString(), out d));
        }

        public static string Get4EndDigits(this string cardNumber)
        {
            string endDigits = "****-****-****-";
            try
            {
                if (cardNumber.Length > 4)
                    endDigits += cardNumber.Substring((cardNumber.Length - 4), 4);
                else throw new LocalException("CardNumber is wrong", MessageText.INVALID_CARD_INFORMATION, "cardNumber", cardNumber);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "Get4EndDigits");
            }
            return endDigits;
        }

        public static string GetEnumCode(this Enum en)
        {
            return Convert.ToString(Convert.ToInt32(en));
        }

        public static int GetEnumNum(this Enum en)
        {
            return Convert.ToInt32(en);
        }

        public static T ConvertToEnum<T>(object objEnum)
        {
            T returnVal;
            try
            {   // this check is for CardChargAmount that is decimal
                if (IsDecimal(objEnum)) objEnum = Convert.ToInt32(objEnum);
                if (Enum.IsDefined(typeof(T), objEnum))
                    returnVal = (T)Enum.Parse(typeof(T), objEnum.ToString(), false);
                else throw new LocalException("Invalid Case on Enum", MessageText.UNKNOWN_ERROR, typeof(T), "objEnum", objEnum);
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Error(ex, "ConvertToEnum");
                throw;
            }
            return returnVal;
        }

        public static long ConvertIPToInt(string ipAddress)
        {
            try
            {
                return (uint)IPAddress.NetworkToHostOrder((int)IPAddress.Parse(ipAddress).Address);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "Utility.ConvertIPToInt");
                throw new LocalException("Cannot ConvertIPToInt on Utility.ConvertIPToInt", MessageText.BAD_ARGUMENT_SENDED, "IPAddrress", ipAddress);
            }
        }

        public static bool CheckCardName(string cardnumber)
        {
            if (Settings.DontCheckNameList.ToSafeString().Split(',').Contains(cardnumber.Substring(6, 1)))
                return false;
            return true;
        }

        public static bool CheckDigitVerification(string value)
        {
            char[] valueArray = value.ToCharArray();
            int checkDigit = (valueArray[valueArray.Length - 1] - '0');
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
            return (calcCD == checkDigit);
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

        public static string GetResultCode(Fanap.IPG.Common.ResultCode resultCode)
        {
            string result = "";
            if (resultCode != Fanap.IPG.Common.ResultCode.All)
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

        public static BillOrganization GetBillorganization(int billOrg)
        {
            var billOrganization = BillOrganization.Unkown;
            try
            {
                billOrganization = ConvertToEnum<BillOrganization>(billOrg);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "Invalid BillOrganization: " + billOrg);
            }
            return billOrganization;
        }

        public static int GetIPGTerminalId()
        {
            return Settings.MyTerminalID;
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

        public static long GetIPGMerchantId()
        {
            return Settings.MyMerchantID;
        }

        public static bool ConvertToMBSSMSManagerValidMobileFormat(ref string mobileNo)
        {
            StaticLogger.Logger.Information(string.Format("Trying to ConvertToMBSSMSManagerValidMobileFormat mobileNo: {0}", mobileNo));
            var inputMobileNo = mobileNo;
            bool isSuccess = false;
            try
            {
                mobileNo = string.Format("0{0}", mobileNo.Substring(mobileNo.Length - 10, 10));
                isSuccess = true;
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, "ConvertToMBSSMSManagerValidMobileFormat");
            }
            catch (Exception ex)
            {
                ex.Data.Add("inputMobileNo:", inputMobileNo);
                ex.Data.Add("result mobileNo:", mobileNo);
                StaticLogger.Logger.Error(ex, "ConvertToMBSSMSManagerValidMobileFormat");
            }

            StaticLogger.Logger.Information("End of ConvertToMBSSMSManagerValidMobileFormat");
            return isSuccess;
        }

        public static bool IsValidAction(int action)
        {
            if (action != (int)MessageCode.EPayment && action != (int)MessageCode.BillPayment
                                                    && action != (int)MessageCode.ChargeCard
                                                    && action != (int)MessageCode.MCITopup)
                return false;
            return true;
        }

        public static int GetMerchantAction(int action)
        {
            int merchAction = action;
            switch (action)
            {
                case (int)MessageCode.EPayment:
                    merchAction = (int)MerchantAct.Epayment;
                    break;
                case (int)MessageCode.ChargeCard:
                    merchAction = (int)MerchantAct.ChargeCardPayment;
                    break;
                case (int)MessageCode.BillPayment:
                    merchAction = (int)MerchantAct.BillPayment;
                    break;
                case (int)MessageCode.MCITopup:
                    merchAction = (int)MerchantAct.Topup;
                    break;
                default:
                    StaticLogger.Logger.Warning("unregognized action:" + action.ToString());
                    break;
            }
            return merchAction;
        }

        //public static bool TerminalAllowedToThisAction(int action, Terminal terminal)
        //{
        //    bool result = true;

        //    switch ((MessageCode)action)
        //    {
        //        case MessageCode.BillPayment:
        //            {
        //                if (!terminal.AllowedBillPayment && !terminal.AllowedShaparakPayment)
        //                    result = false;
        //            }
        //            break;
        //        case MessageCode.ChargeCard:
        //            {
        //                if (!terminal.AllowedShaparakPayment)
        //                    result = false;
        //            }
        //            break;
        //    }
        //    return result;
        //}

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

        public static List<Field63> Field63Parser(string field63Data)
        {
            List<Field63> Field63s = new List<Field63>();
            try
            {
                StaticLogger.Logger.Information(string.Format("start Field63Parser field63data : {0}", field63Data));
                int rangeOfData = field63Data.Substring(32, 3).ToSafeInt();
                int numberOfRows = rangeOfData / 59;
                string mainData = field63Data.Substring(35, rangeOfData).ToSafeString();
                for (int i = 0; i < numberOfRows; i++)
                {
                    bool isMainSheba = (mainData.Substring((i * 59) + 0, 1).ToSafeInt() == 1) ? true : false;
                    string sheba = mainData.Substring((i * 59) + 1, 34);
                    string amountToMerchant = mainData.Substring((i * 59) + 35, 12);
                    string amountToSettelment = mainData.Substring((i * 59) + 47, 12);

                    Field63 objField63 = new Field63(sheba, amountToMerchant, amountToSettelment, isMainSheba);
                    Field63s.Add(objField63);
                }
            }

            catch (Exception ex)
            {
                StaticLogger.Logger.Error(string.Format("Error on Field63Parser field63data : {0}", field63Data));
            }
            return Field63s;
        }

        public static bool SetSeqNumberTranDateByCaller()
        {
            return Settings.SetSeqNumberTranDateByCaller;
        }       

        public static bool IsInsurancePayment(string billId)
        {
            bool IsInsured = false;
            StaticLogger.Logger.Information(string.Format("start IsInsurancePayment billId:{0}", billId));
            try
            {
                int serviceProviderID = billId.ToCharArray()[billId.Length - 2] - '0';
                if (serviceProviderID == (int)BillOrganization.Undefined)
                {
                    int length = billId.Length;
                    string companyCode = billId.Substring(length - 5, 3);
                    List<string> availableInsuranceComCode = Settings.AvailableInsuranceComCode.ToSafeString().Split(',').ToList();
                    if (availableInsuranceComCode.Any(e => e == companyCode))
                        IsInsured = true;
                }

            }
            catch (Exception ex)
            {
                ex.Data.Add("billId", billId);
                StaticLogger.Logger.Error(ex, "IsInsurancePayment Function");
            }
            StaticLogger.Logger.Information("Finish IsInsurancePayment ");
            return IsInsured;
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

        public static Language GetCurrentLanguage()
        {
            return Thread.CurrentThread.CurrentUICulture.ToString() == "en-US" ? Language.En : Language.Fa;
        }

        public static bool UseRedisForTransactions()
        {

            bool res = false;
            try
            {
                res = Settings.UseRedisForTransaction && Settings.UseRedis;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, ex.Message);
            }
            return res;
        }
    }

    public class VerificationState
    {
        public PaymentVerification PayVerification { get; set; }
    }
}
