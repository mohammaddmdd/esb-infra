using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.InnerBankCashingForElectronicCheque.Builders.RequestModelBuilder.Properties
{
    public class OptionalHolderIdentifierType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.HolderIdentifierType);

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
