using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.Cheque.ExternalChequeDeposit.Builders.RequestModelBuilder.Properties
{
    public class OptionalShahabCode : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = "Acquires[0].ShahabCode";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }) 
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = "Acquires[0].ShahabCode";
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get(13)) }),
                        ExtraData = extraData
                    }
                };
            }
        }
    }
}
