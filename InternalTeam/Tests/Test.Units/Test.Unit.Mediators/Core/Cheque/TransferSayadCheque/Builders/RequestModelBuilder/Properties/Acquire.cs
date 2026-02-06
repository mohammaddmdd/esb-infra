using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Models;

namespace Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Builders.RequestModelBuilder.Properties
{
    public class Acquires : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModel.Acquires);
                var extraData = new[] { propertyName };

                var theoryData = new TheoryData<InputTest>()
                {
                      InputTest.Set(
                        rsCode: new[] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        extraData: extraData),

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        extraData: extraData),

                   
                };

                return theoryData;
            }
        }
    }
}
