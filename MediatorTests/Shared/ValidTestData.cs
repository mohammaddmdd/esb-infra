using System;

namespace MediatorTests.Shared
{
    //todo: move to infrastructure or other appropriate place
    public class ValidTestData
    {
        
        public const string AShamsiDate = "1394/01/01";
        public const string ShamsiFromDate = "1398/01/01";
        public const string ShamsiToDate = "1399/01/01";
        public const string CustomerNumber = "295731";
        public const string BranchCode = "1";
        public const string TransactionIdWithFourPart = "0.0.0.0:8080$98_1584537152023_admin_10.20.11.112_100";
        //todo: complete => public const  string TransactionNumberWithThreePart = string.Empty;
        public const string ReferenceNumber = "9811050571000001";
        public const string traceNumber = "981105051";
        public const string IbanWithIR = "IR390570000112010000002001";
        public const string IbanWithoutIR = "390570000112010000002001";
        public const string DepositNumber = "1.13.10074.133";
        public const string CustomerId = "10010";
        public const string SayadId = "5373990000274571";
        public const string NationalCode = "2593440147";
        public const string MobileNumber = "09121155265";
        public const string Amount = "20000";
        public const string AccountNumber = "2318000111157953";
        
        public const string CardNumber = "5022291059290900";
        public const string Pin2 = "12345";
        public const string CVV2 = "352";
        public const string ClientIp = "10100522";
        public const string ExpireYear = "99";
        public const string ExpireMonth = "10";

        public const string ContentType_XmlFormUrlEncoded = "application/x-www-form-urlencoded";
        public const string ContentType_PlainText = "text/plain";
        public const string ContentType_Json = "application/json";

        public const int EsbSuccessRsCode = 1;
        public const int EsbGeneralUnSuccessRsCode = 0;
        public const string EsbSuccessFaMessage = "عمليات با موفقيت انجام شد";
        public const string EsbSuccessEnMessage = "The operation finished successfuly";

        public static int? GetNullableRandomNumber(int min, int max)
        {
            if (Faker.Boolean.Random())
                return null;

            return Faker.RandomNumber.Next(min, max);
        }

        public static int? GetNullableRandomNumberNotInRange(int min, int max)
        {
            if (Faker.Boolean.Random())
                return null;

            if (Faker.Boolean.Random())
                return Faker.RandomNumber.Next(Int32.MinValue, min - 1);

            return Faker.RandomNumber.Next(max + 1, Int32.MaxValue);
        }

        public static bool? GetNullableRandomBool()
        {
            if (Faker.Boolean.Random())
                return null;

            return Faker.Boolean.Random();
        }
    }


}