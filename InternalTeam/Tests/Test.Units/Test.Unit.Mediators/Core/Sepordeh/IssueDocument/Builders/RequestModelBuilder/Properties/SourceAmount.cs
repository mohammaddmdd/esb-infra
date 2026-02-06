using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder.Properties
{
    public class SourceAmount : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.SourceAmount);
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get()) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.InvalidTransactionPrice.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => 0) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.InvalidTransactionPrice.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.DecimalMaker.Get()) }),
                        extraData: extraData)
                };
            }
        }
    }
}
