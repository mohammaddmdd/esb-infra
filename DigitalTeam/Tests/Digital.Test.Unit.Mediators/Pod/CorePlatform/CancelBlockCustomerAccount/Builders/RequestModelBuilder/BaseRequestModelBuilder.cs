using AutoFixture;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CancelBlockCustomerAccount.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : BaseModelBuilder
    {
        public static InputRequest ValidModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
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

        private static InputRequest BuildValidModel()
        {
            return GetFullSuccessInputRequest(Fixture.Build<InputRequest>().Create(), new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequest.Iban)}", Value = "IR" + RandomGenerator.IntegerMaker.Get(900000000, 999999999) },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequest.Port)}", Value = "Pod" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = $"{nameof(InputRequest.TransactionId)}", Value = RandomGenerator.GenerateTransactionIdFourParts("5163") }
                   });
        }
    }
}