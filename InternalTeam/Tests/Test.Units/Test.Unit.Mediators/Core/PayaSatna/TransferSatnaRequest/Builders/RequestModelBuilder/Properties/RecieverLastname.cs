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
    public class RecieverLastname : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.RecieverLastname)}",c=>false)
                         }),
                        new[] { nameof(InputRequestTest.RecieverLastname) }
                    ),
                     InputTest.Set(
                         new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.RecieverLastname)}",c=>RandomGenerator.StringMaker.Get())
                         }),
                        new[] { nameof(InputRequestTest.RecieverLastname) }
                    )
                };
                return theoryData;
            }
        }
    }
}
