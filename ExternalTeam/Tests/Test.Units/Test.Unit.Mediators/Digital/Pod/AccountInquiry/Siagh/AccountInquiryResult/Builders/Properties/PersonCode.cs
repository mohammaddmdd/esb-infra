using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryOrder.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.Properties
{
    internal class PersonCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                   GenerateDestructed(null),
                   GenerateDestructed(string.Empty),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(9)),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(12)),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(14)),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(10),PersonTypes.LegalPerson),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(11),PersonTypes.RealPerson),
                   GenerateDestructed(RandomGenerator.StringMaker.GetNumeric(13),PersonTypes.RealPerson),
                   GenerateDestructed(RandomGenerator.StringMaker.Get()),
                    InputTest.Set(new[] { (int)AhkamRsCode.InvalidPersonCode },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(PodInputRequest.PersonCode)}")
                    }),
                    new[] { nameof(PodInputRequest.PersonCode) }
                    ),
                };
                return theoryData;
            }
        }
        private static InputTest GenerateDestructed(object input)
        {
            return InputTest.Set(new[] { (int)AhkamRsCode.InvalidPersonCode },
                      DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                      {
                         DestructionSetting.Set($"{nameof(PodInputRequest.PersonCode)}",c=>input)
                      }),
                      new[] { nameof(PodInputRequest.PersonCode) }
                      );
        }
        private static InputTest GenerateDestructed(object input, PersonTypes personType)
        {
            return InputTest.Set(new[] { (int)AhkamRsCode.InvalidPersonCode },
                      DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                      {
                         DestructionSetting.Set($"{nameof(PodInputRequest.PersonType)}",c=>((int)personType).ToString()),
                         DestructionSetting.Set($"{nameof(PodInputRequest.PersonCode)}",c=>input)
                      }),
                      new[] { nameof(PodInputRequest.PersonCode) }
                      );
        }

    }

}

