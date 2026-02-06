using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Cheque.TransferSayadCheque.Builders.RequestModelBuilder.Properties
{
    public class AcquireIban : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModel.AcquireIban);
                var extraData = new[] { propertyName };

                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(
                        rsCode: new[] { RsCodeResource.InvalidIbanLength.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.GetNumeric(3)) }),
                        extraData: extraData),
                     InputTest.Set(
                        rsCode: new[] { RsCodeResource.InvalidIbanLength.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.GetNumeric(30)) }),
                        extraData: extraData),

                };

                return theoryData;
            }
        }
    }
}
