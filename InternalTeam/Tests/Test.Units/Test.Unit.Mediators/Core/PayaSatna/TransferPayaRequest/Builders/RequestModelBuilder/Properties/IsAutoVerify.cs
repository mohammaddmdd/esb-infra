using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Builders.RequestModelBuilder.Properties
{
    public class IsAutoVerify : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInValidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.IsAutoVerify);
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