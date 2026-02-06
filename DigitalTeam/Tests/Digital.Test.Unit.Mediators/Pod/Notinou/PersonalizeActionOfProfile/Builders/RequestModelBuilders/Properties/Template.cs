using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Models.InputRequestModels;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.PersonalizeActionOfProfile.Builders.RequestModelBuilders.Properties
{
    internal class Template : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomizationRequest)}.{nameof(InputCustomizationRequestTest.Template)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomizationRequest)}.{nameof(InputCustomizationRequestTest.Template)}", c => null)
                    })),
                    
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomizationRequest)}.{nameof(InputCustomizationRequestTest.Template)}", c => " ")
                    })),
                    
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(SuccessRequestModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.CustomizationRequest)}.{nameof(InputCustomizationRequestTest.Template)}", c => string.Empty)
                    }))
                };

                return theoryData;
            }
        }
    }
}
