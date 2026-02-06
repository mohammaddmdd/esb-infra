using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;

// ReSharper disable once CheckNamespace
namespace ServiceBus.ApiGateway.Infra.Utility.Concretes
{
    //public class MobileUtil : IMobileUtil
    //{
    //    public bool IsValidMobilNumber(string number, string countyCode)
    //    {
    //        try
    //        {
    //            PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();
    //            PhoneNumber phone = phoneUtil.Parse(number, countyCode);
    //            return phoneUtil.GetNumberType(phone) == PhoneNumberType.MOBILE;
    //        }
    //        catch (Exception)
    //        {
    //            return false;
    //        }
    //    }

    //    public string FormatMobileNumber(string number, string countyCode)
    //    {
    //        if (number.StartsWith("00"))
    //            number = "+" + number.Replace(" ", "").Remove(0, 2);

    //        PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();
    //        PhoneNumber phone = phoneUtil.Parse(number, countyCode);
    //        return phoneUtil.Format(phone, PhoneNumberFormat.E164);
    //    }

    //    public string GetRegionCode(string number)
    //    {
    //        PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();
    //        PhoneNumber phone = phoneUtil.Parse(number, "");
    //        int countryCode = phone.CountryCode;
    //        string regCode = phoneUtil.GetRegionCodeForCountryCode(countryCode);

    //        return regCode;
    //    }

    //    public string GetMobileNumberWithStar(string number, int digitNumbersFromLeft, int digitNumbersFromRight)
    //    {
    //        PhoneNumberUtil phoneUtil = PhoneNumberUtil.GetInstance();

    //        PhoneNumber phoneNumber = phoneUtil.Parse(number, "");

    //        string mobileNumber = phoneUtil.Format(phoneNumber, PhoneNumberFormat.NATIONAL).Replace(" ", string.Empty);

    //        int len = mobileNumber.Length;
    //        string result = (mobileNumber.Substring(0, digitNumbersFromLeft) +
    //                        new string('*', len - (digitNumbersFromLeft + digitNumbersFromRight)) +
    //                        mobileNumber.Substring(len - digitNumbersFromRight, digitNumbersFromRight));

    //        return result;
    //    }
    //}
}
