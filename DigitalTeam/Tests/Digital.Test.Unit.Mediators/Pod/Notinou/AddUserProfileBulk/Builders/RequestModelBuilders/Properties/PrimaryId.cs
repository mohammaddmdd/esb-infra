using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Builders.RequestModelBuilders.Properties
{
    public class PrimaryId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"UserProfileRequest[0].PrimaryId", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"UserProfileRequest[0].PrimaryId")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"UserProfileRequest[0].PrimaryId", c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"UserProfileRequest[0].PrimaryId", c => " ")
                    })),
                };
               
                return theoryData;
            }
        }
    }
}
