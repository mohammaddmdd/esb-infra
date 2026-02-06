using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Models;
using Xunit;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Builders.RequestModelBuilder.Properties
{
    public class OptionalSourceDepositCommission : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.SourceDepositCommission);

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: new [] { propertyName }),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: new [] { propertyName }),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: new [] { propertyName })
                 };
            }
        }
    }
}
