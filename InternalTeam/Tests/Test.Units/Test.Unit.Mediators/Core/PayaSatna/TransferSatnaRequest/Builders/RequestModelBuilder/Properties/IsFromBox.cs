using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Builders.RequestModelBuilder.Properties
{
    public class IsFromBox : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInValidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.IsFromBox);
                var theoryData = new TheoryData<InputTest>()
                {
                   InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                 };

                return theoryData;
            }
        }
    }
}