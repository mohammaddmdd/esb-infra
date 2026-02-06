using AutoFixture;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Notinou.GetProfileEvents.Builders.RequestModelBuilder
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
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.NullableLong, Name = $"{nameof(InputRequest.Size)}", Value = RandomGenerator.LongMaker.Get(1,1).ToSafeString()}
                   });
        }
    }
}