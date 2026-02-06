using Xunit;
using Faker;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Models;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Shares;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.RequestModel
{

    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
        public static InputRequestTest SendSMSValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            SendSMSValidModel = SendSMSFalseBuildValidModel();
        }

        //public static TheoryData<InputTest> SuccessModel
        //{
        //    get
        //    {
        //        var theoryData = new TheoryData<InputTest>()
        //        {
        //            InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
        //        };

        //        return theoryData;
        //    }
        //}
        public static TheoryData<InputTest> SendSMSFalseSuccess
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },SendSMSValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest SendSMSFalseBuildValidModel()
        {
            return new InputRequestTest
            {

                PayeeCard = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalTypeCode = RandomGenerator.StringMaker.GetNumeric(2),
                Action = RandomGenerator.StringMaker.GetNumeric(2),
                CardAcceptorName = null,
                CardAcceptorUrl = Internet.Url(),
                CardAcceptorEmail = Internet.Email(),
                AcceptorTerminalId = RandomGenerator.StringMaker.GetNumeric(8),
                OtpRequesterId = RandomGenerator.StringMaker.GetNumeric(6),
                Amount = RandomGenerator.StringMaker.GetNumeric(6),
                Acquire = RandomGenerator.StringMaker.Get(),
                CardAcceptorTel = Phone.Number(),
                CardNumber = $"{HarimConst.PasargadPreNumber}{RandomGenerator.StringMaker.GetNumeric(8)}",
                SendSMS = false
            };
        }

        private static InputRequestTest BuildValidTavonTosanModel(string cardNumber)
        {
            return new InputRequestTest
            {
                PayeeCard = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalTypeCode = RandomGenerator.StringMaker.GetNumeric(2),
                Action = RandomGenerator.IntegerMaker.Get(2, 19).ToString(),
                CardAcceptorName = null,
                CardAcceptorUrl = Internet.Url(),
                CardAcceptorEmail = Internet.Email(),
                AcceptorTerminalId = RandomGenerator.StringMaker.GetNumeric(8),
                OtpRequesterId = RandomGenerator.StringMaker.GetNumeric(6),
                Amount = "0",
                Acquire = RandomGenerator.StringMaker.Get(),
                CardAcceptorTel = Phone.Number(),
                CardNumber = HarimConst.PasargadCardNumber,
                SendSMS = RandomGenerator.BoolMaker.Get(),
            };
        }
        public static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest
            {
                PayeeCard = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalTypeCode = RandomGenerator.StringMaker.GetNumeric(2),
                Action = RandomGenerator.IntegerMaker.Get(2,19).ToString(),
                CardAcceptorName = null,
                CardAcceptorUrl = Internet.Url(),
                CardAcceptorEmail = Internet.Email(),
                AcceptorTerminalId = RandomGenerator.StringMaker.GetNumeric(8),
                OtpRequesterId = RandomGenerator.StringMaker.GetNumeric(6),
                Amount = "0",
                Acquire = RandomGenerator.StringMaker.Get(),
                CardAcceptorTel = Phone.Number(),
                CardNumber = HarimConst.PasargadCardNumber,
                SendSMS=RandomGenerator.BoolMaker.Get(),
            };
        }
        public static InputRequestTest BuildValidModel(string cardNumber)
        {
            return new InputRequestTest
            {
                PayeeCard = RandomGenerator.StringMaker.GetNumeric(16),
                TerminalTypeCode = RandomGenerator.StringMaker.GetNumeric(2),
                Action = RandomGenerator.IntegerMaker.Get(2, 19).ToString(),
                CardAcceptorName = null,
                CardAcceptorUrl = Internet.Url(),
                CardAcceptorEmail = Internet.Email(),
                AcceptorTerminalId = RandomGenerator.StringMaker.GetNumeric(8),
                OtpRequesterId = RandomGenerator.StringMaker.GetNumeric(6),
                Amount = "0",
                Acquire = RandomGenerator.StringMaker.Get(),
                CardAcceptorTel = Phone.Number(),
                CardNumber = cardNumber,
                SendSMS = RandomGenerator.BoolMaker.Get(),
            };
        }
    }
}
