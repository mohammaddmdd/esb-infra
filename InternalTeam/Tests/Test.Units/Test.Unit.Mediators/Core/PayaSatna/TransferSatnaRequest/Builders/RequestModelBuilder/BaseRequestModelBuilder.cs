using ServiceBus.ApiGateway.BTM.Helpers;
using System.Globalization;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.RequestModelBuilder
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
                Amount = RandomGenerator.LongMaker.Get(),
                DestionationDepNum = RandomGenerator.StringMaker.Get(),
                DestinationDepNum = RandomGenerator.StringMaker.GetNumeric(10),
                RecieverName = RandomGenerator.StringMaker.GetNumeric(10),
                RecieverLastname = RandomGenerator.StringMaker.Get(),
                TransactionDate = $"{year}/{month.ToString("D2")}/{day.ToString("D2")}",
                SourceDepNum = RandomGenerator.StringMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                CommissionDepositNumber = RandomGenerator.StringMaker.Get(),
                DetailType = RandomGenerator.StringMaker.Get(),
                TransactionId = RandomGenerator.GenerateTransactionIdFourParts(string.Empty),
                IsAutoVerify = RandomGenerator.BoolMaker.Get(),
                Reversible = RandomGenerator.BoolMaker.Get(),
                TransactionBillNumber = RandomGenerator.StringMaker.Get(),
                SenderReturnDepositNumber = RandomGenerator.StringMaker.Get(),
                SenderCustomerNumber = RandomGenerator.StringMaker.Get(),
                UserName = RandomGenerator.StringMaker.Get(),
                Password = RandomGenerator.StringMaker.Get(),
                CurrentBranch = RandomGenerator.StringMaker.Get(),
                Client = RandomGenerator.StringMaker.Get(),
                SentToCentralBankIban = RandomGenerator.StringMaker.Get(),
                SenderShahabCode = RandomGenerator.StringMaker.Get(),
                SenderPostalCode = RandomGenerator.StringMaker.Get(),
                SenderNationalCode = RandomGenerator.StringMaker.Get(),
                SenderNameOrCompanyType = RandomGenerator.StringMaker.Get(),
                SenderFamilyNameOrCompanyName = RandomGenerator.StringMaker.Get(),
                IsFromBox = RandomGenerator.BoolMaker.Get(),
            };
        }
    }
}