using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.ReverseUnsuccessfullyDocuments.Builders.RequestModelBuilder.Properties
{
    public class Identifier : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.Identifier);

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: new [] { propertyName }),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: new [] { propertyName }),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: new [] { propertyName })
                 };
            }
        }
    }
}
