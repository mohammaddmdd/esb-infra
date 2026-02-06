using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Mediator.CMSCif.GetCardBalance
{
    class ConvertToIBan
    {
        public static (bool IsSuccess, string StringResult) ConvertAccountNumberToIBAN(string accountNumber, string cardNumber)
        {
            string bankCode = cardNumber.Substring(0, 6);// ConfigUtil.getProperty(ConfigUtil.TRANSFER_TO_ACCOUNT_SEPAH_BANK_CODE);
            if (string.IsNullOrWhiteSpace(bankCode))
                return (false, string.Empty);
            string bbanACC = PadLeftZeros(accountNumber, 19);
            string checkDigit = GenerateCDIBAN(bankCode + bbanACC);
            return (true, "IR" + checkDigit + bankCode + bbanACC);
        }

        private static string GenerateCDIBAN(string bban)
        {

            string baseIban = bban + "182700";//I = 18 , R = 27
            //BigInteger bigInteger = new BigInteger(baseIban.replaceFirst("0*", ""));
            int first0 = baseIban.IndexOf("0");
            string newBaseIban = baseIban;
            if (first0 > 0)
                newBaseIban = baseIban.Substring(0, first0);

            BigInteger bigInteger = new BigInteger(Encoding.ASCII.GetBytes(newBaseIban));
            int mod = (int)(bigInteger % new BigInteger(Encoding.ASCII.GetBytes("97")));// (12 mod 15);  0 //bigInteger.mod(new BigInteger("97")).intValue();
            int checkDigit = 98 - mod;
            return PadLeftZeros(checkDigit.ToString(), 2);
        }

        public static string PadLeftZeros(string inputString, int length)
        {
            return inputString.PadLeft(length, '0');
        }
/*
        public static String convertAccountNumberToIBAN(String accountNumber) throws ISOException
        {
            String bankCode = ConfigUtil.getProperty(ConfigUtil.TRANSFER_TO_ACCOUNT_SEPAH_BANK_CODE);
            if (!Util.hasText(bankCode)) {
            throw new ISOException("Bank code is Empty");
                }
                String bbanACC = padLeftZeros(accountNumber, 19);
                String checkDigit = generateCDIBAN(bankCode + bbanACC);
            return "IR" + checkDigit + bankCode + bbanACC;
        }

        private static String generateCDIBAN(String bban)
        {
            String baseIban = bban + "182700";//I = 18 , R = 27
            BigInteger bigInteger = new BigInteger(baseIban.replaceFirst("0*", ""));
            Integer mod = bigInteger.mod(new BigInteger("97")).intValue();
            Integer checkDigit = 98 - mod;
            return padLeftZeros(checkDigit.toString(), 2);
        }

        public static String padLeftZeros(String inputString, int length)
        {
            if (inputString.length() >= length)
            {
                return inputString;
            }
            StringBuilder sb = new StringBuilder();
            while (sb.length() < length - inputString.length())
            {
                sb.append('0');
            }
            sb.append(inputString);

            return sb.toString();
        }

  
 */ 

    }
}
