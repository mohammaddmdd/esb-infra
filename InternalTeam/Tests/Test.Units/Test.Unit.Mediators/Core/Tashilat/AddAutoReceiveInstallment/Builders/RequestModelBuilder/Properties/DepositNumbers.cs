using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.AddAutoReceiveInstallment.Builders.RequestModelBuilder.Properties
{
    public class DepositNumbers : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(RequestModelTest.DepositNumbers);
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => new List<string>(){ string.Empty}) }),
                        extraData: extraData)
                 };
            }
        }
    }
}
