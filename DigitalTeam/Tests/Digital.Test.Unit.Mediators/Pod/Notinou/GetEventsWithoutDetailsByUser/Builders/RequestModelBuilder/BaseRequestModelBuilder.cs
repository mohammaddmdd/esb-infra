using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Shared;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder : GeneralInputRequestModel<InputRequestTest>
    {
        public static InputRequestTest SuccessRequestModel { get; }

        static BaseRequestModelBuilder()
        {
            SuccessRequestModel = BuildValidModel();
        }

        private static InputRequestTest BuildValidModel()
        {
            return BuildSuccessInputRequest(new List<PropertyDetail>
            {
                new PropertyDetail() { DataType = ObjectGeneratorDataType.NullableInt, Name = $"{nameof(InputRequestTest.Size)}", Value = ConstVariables.MaxSize.GenerateRandomNumberLessThanMaxSize() }
            });
        }
    }
}