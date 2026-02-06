using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.RealSignerProperties
{
    public class ShahabIdSigner : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyName = "transfer.signers[0].signer.shahabId";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => string.Empty)
                    }),
                    new []{ propertyName }
                    ),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),
                    new []{ "transfer.signers[0].signer.ShahabId" }
                    ),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),
                    new []{ propertyName }
                    ),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.GetNumeric(15))
                    }),
                    new []{ propertyName }
                    ),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.GetNumeric(17))
                    }),
                    new []{ propertyName }
                    ),
                };

                return theoryData;
            }
        }
    }
}
