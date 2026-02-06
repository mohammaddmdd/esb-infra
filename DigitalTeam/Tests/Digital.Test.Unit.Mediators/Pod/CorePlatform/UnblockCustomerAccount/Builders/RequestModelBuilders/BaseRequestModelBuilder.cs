using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.UnblockCustomerAccount.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }

        public static InputRequest DefaultValuesModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            DefaultValuesModel = BuildDefaultValuesModel();
        }

        public static TheoryData<InputTest> SuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessfulModelWithSetDefaultValues
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() } , DefaultValuesModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                BlockId = RandomGenerator.StringMaker.Get(),
                BlockLetterNumber = RandomGenerator.StringMaker.Get(),
                Iban = RandomGenerator.StringMaker.GetNumeric(8),
                LetterCause = RandomGenerator.StringMaker.Get(),
                LetterDate = RandomGenerator.DateTimeMaker.GetShamsiDateTime(),
                LetterDescription = RandomGenerator.StringMaker.Get(),
                LetterFileAddress = RandomGenerator.StringMaker.Get(),
                LetterNumber = RandomGenerator.StringMaker.Get(),
                LetterTitle = RandomGenerator.StringMaker.Get(),
                Organization = RandomGenerator.IntegerMaker.Get(),
                TransactionId = $"C5163-E{RandomGenerator.StringMaker.GetNumeric(10)}/{RandomGenerator.StringMaker.GetNumeric(3)}/{RandomGenerator.StringMaker.GetNumeric(4)}-{RandomGenerator.StringMaker.GetNumeric(4)}",
                UnblockOrganization = RandomGenerator.IntegerMaker.Get(),
                Port = ConstVariables.Pod
            };
        }

        private static InputRequest BuildDefaultValuesModel()
        {
            return new InputRequest()
            {
                BlockId = string.Empty,
                BlockLetterNumber = RandomGenerator.StringMaker.Get(),
                Iban = $"IR{RandomGenerator.StringMaker.GetNumeric(8)}",
                LetterCause = RandomGenerator.StringMaker.Get(),
                LetterDate = string.Empty,
                LetterDescription = string.Empty,
                LetterFileAddress = RandomGenerator.StringMaker.Get(),
                LetterNumber = RandomGenerator.StringMaker.Get(),
                LetterTitle = string.Empty,
                Organization = RandomGenerator.IntegerMaker.Get(),
                TransactionId = $"C5163-E{RandomGenerator.StringMaker.GetNumeric(10)}/{RandomGenerator.StringMaker.GetNumeric(3)}/{RandomGenerator.StringMaker.GetNumeric(4)}-{RandomGenerator.StringMaker.GetNumeric(4)}",
                UnblockOrganization = RandomGenerator.IntegerMaker.Get()
            };
        }
    }
}
