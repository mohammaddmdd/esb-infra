using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Builders.RequestModelBuilder.Properties
{
    public class TransactionId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.TransactionId);
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.TransactionIdIsNotCorrect.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.GetGuid()) }),
                        extraData: extraData),


                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModelIsSpecial, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModelIsSpecial, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(TopicValidModelIsSpecial, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: extraData)
                };
            }
        }
    }
}
