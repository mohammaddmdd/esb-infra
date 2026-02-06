using ServiceBus.ApiGateway.BTM.Helpers;
using Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.Wrappers.CheckInputIsPod.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        internal static InputRequestModelTest ValidModel { get; }
        internal static InputRequestModelTest ValidModelPodFormat { get; }
        internal static InputRequestModelTest InvalidModelWrongLen { get; }
        internal static InputRequestModelTest InvalidModelNotPodFormat { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidModelPodFormat = BuildValidModelWithPodFormat();
            InvalidModelWrongLen = BuildInvalidModelWrongLen();
            InvalidModelNotPodFormat = BuildInvalidModelNotPodFormat();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson()),
                    InputTest.Set(new [] {RsCodeResource.SuccessResult.ToSafeInt()}, ValidModelPodFormat.ToJson()),
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnSuccessModelWrongCardNumber
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() }, InvalidModelWrongLen.ToJson()),
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> UnSuccessModelNotPodFormat
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(null, InvalidModelNotPodFormat.ToJson()),
                };
                return theoryData;
            }
        }

        private static InputRequestModelTest BuildValidModel()
        {
            return new InputRequestModelTest
            {
                CardNumber = RandomGenerator.StringMaker.GetNumeric(16),
            };
        }

        private static InputRequestModelTest BuildValidModelWithPodFormat()
        {
            var cardnumber = RandomGenerator.StringMaker.GetNumeric(16);
            cardnumber = cardnumber.Replace(cardnumber[6], '1');
            cardnumber = cardnumber.Replace(cardnumber[7], '5');
            return new InputRequestModelTest
            { 
                CardNumber = cardnumber,
            };
        }

        private static InputRequestModelTest BuildInvalidModelWrongLen()
        {
            return new InputRequestModelTest
            {
                CardNumber = RandomGenerator.StringMaker.GetNumeric(15),
            };
        }

        private static InputRequestModelTest BuildInvalidModelNotPodFormat()
        {
            var cardnumber = RandomGenerator.StringMaker.GetNumeric(16);
            cardnumber = cardnumber.Replace(cardnumber[6], '2');
            cardnumber = cardnumber.Replace(cardnumber[7], '6');
            return new InputRequestModelTest
            {
                CardNumber = cardnumber,
            };
        }
    }
}
