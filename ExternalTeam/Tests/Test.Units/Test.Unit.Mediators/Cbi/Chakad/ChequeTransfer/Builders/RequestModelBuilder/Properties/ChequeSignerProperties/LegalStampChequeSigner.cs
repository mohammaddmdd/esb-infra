using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.ChequeTransfer.Models;
using Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.ChequeSignerProperties
{
    internal class LegalStampChequeSigner : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyPath = "transfer.signers[0].legalStamp";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath, c => RandomGenerator.StringMaker.Get())
                    }),
                    new []{ "transfer.signers[0].legalStamp" }
                    ),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath, c => null)
                    }),
                    new []{ "transfer.signers[0].LegalStamp" }
                    ),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath)
                    }),
                    new []{ "transfer.signers[0].LegalStamp" }
                    ),
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.IntegerMaker.Get(10,20))
                    }),
                    new []{ "transfer.signers[0].legalStamp" }
                    ),
                };

                return theoryData;
            }
        }
    }
}