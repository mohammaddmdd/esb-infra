using ServiceBus.ApiGateway.BTM.Helpers;
using System.Globalization;
using Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            PersianCalendar calendar = new PersianCalendar();
            int year = calendar.GetYear(System.DateTime.Now);
            int month = calendar.GetMonth(System.DateTime.Now);
            int day = calendar.GetDayOfMonth(System.DateTime.Now);
            return new InputRequestTest()
            {
                DetailType = RandomGenerator.StringMaker.Get(),
                Amount = RandomGenerator.LongMaker.Get(),
                TransactionBillNumber = RandomGenerator.StringMaker.GetNumeric(10),
                DestinationIban = RandomGenerator.StringMaker.GetNumeric(10),
                RecieverFullName = RandomGenerator.StringMaker.Get(),
                TransactionDate = $"{year}/{month.ToString("D2")}/{day.ToString("D2")}",
                SourceDepNum = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                SrcComment = RandomGenerator.StringMaker.Get(),
                DestComment = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                NationalCode = RandomGenerator.StringMaker.Get(),
                PhoneNumber = RandomGenerator.StringMaker.Get(),
                MobileNumber = RandomGenerator.StringMaker.Get(),
                Address = RandomGenerator.StringMaker.Get(),
                CommissionDepositNumber = RandomGenerator.StringMaker.Get(),
                IsAutoVerify = RandomGenerator.BoolMaker.Get(),
                Reversible = RandomGenerator.BoolMaker.Get(),
                CustomerNumber = RandomGenerator.StringMaker.Get(),
                SourceTMBillNumber = RandomGenerator.StringMaker.Get(),
                SenderReturnDepositNumber = RandomGenerator.StringMaker.Get(),
                UserName = RandomGenerator.StringMaker.Get(),
                Password = RandomGenerator.StringMaker.Get(),
                CurrentBranch = RandomGenerator.StringMaker.Get(),
                Client = RandomGenerator.StringMaker.Get(),
                FullName = RandomGenerator.StringMaker.Get(),
                ShahabCode = RandomGenerator.StringMaker.Get(),
                PostalCode = RandomGenerator.StringMaker.Get(),
                Nationality = RandomGenerator.StringMaker.Get(),
                SentToCentralBankIban = RandomGenerator.StringMaker.Get(),
                IsFromBox = RandomGenerator.BoolMaker.Get(),
                GlobalInputBody = RandomGenerator.StringMaker.Get(),
                AsyncTrackerId = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}