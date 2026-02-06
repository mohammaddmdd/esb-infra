using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models;
using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Builders.RequestModelBuilder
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
                
            }, true);
        }
    }
}