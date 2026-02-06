using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; set; }

        static BaseRequestModelBuilder()
        {
            SuccessRequestModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest(new List<PropertyDetail>
            {
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.Iban)}", Value = "IR" + RandomGenerator.IntegerMaker.Get(900000000, 999999999) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.Number)}", Value = RandomGenerator.StringMaker.GetNumeric(5) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.BlockLetterCause)}", Value = RandomGenerator.StringMaker.GetNumeric(3) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.Currency)}", Value = RandomGenerator.StringMaker.Get(3) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.LetterTitle)}", Value = RandomGenerator.StringMaker.Get(5) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.LetterDescription)}", Value = RandomGenerator.StringMaker.GetNumeric(5) },
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequestTest.TransactionId)}", Value = $"C5163-E{RandomGenerator.StringMaker.GetNumeric(10)}/{RandomGenerator.StringMaker.GetNumeric(3)}/{RandomGenerator.StringMaker.GetNumeric(4)}-{RandomGenerator.StringMaker.GetNumeric(4)}" }
            }, true);
        }
    }
}