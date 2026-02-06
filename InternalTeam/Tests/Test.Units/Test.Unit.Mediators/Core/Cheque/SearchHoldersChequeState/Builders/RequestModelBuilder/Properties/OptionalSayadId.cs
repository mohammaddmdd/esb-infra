using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.SearchHoldersChequeState.Builders.RequestModelBuilder.Properties
{
    public class OptionalSayadId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.SayadId);
                var extraData = new[] { propertyName };

                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: extraData)
                };

                return theoryData;
            }
        }
    }
}
