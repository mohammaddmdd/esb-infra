using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.ChangePrimaryProfiles.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.ChangePrimaryProfiles.Models.InputRequestModel;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.ChangePrimaryProfiles.Builders.RequestModelBuilders.Properties
{
    public class PrimaryProfiles : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryProfiles)}", c => new List<InputPrimaryProfilesTest>())
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryProfiles)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryProfiles)}", c => null)
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> MaxSizeModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.PrimaryProfiles)}", c => new List<InputPrimaryProfilesTest> { new InputPrimaryProfilesTest { PrimaryId = RandomGenerator.StringMaker.Get() , PrimaryIdType = RandomGenerator.StringMaker.Get() }, new InputPrimaryProfilesTest{ PrimaryId = RandomGenerator.StringMaker.Get() , PrimaryIdType = RandomGenerator.StringMaker.Get()} , new InputPrimaryProfilesTest{ PrimaryId = RandomGenerator.StringMaker.Get() , PrimaryIdType = RandomGenerator.StringMaker.Get() }  })
                    }))
                };

                return theoryData;
            }
        }
    }
}
