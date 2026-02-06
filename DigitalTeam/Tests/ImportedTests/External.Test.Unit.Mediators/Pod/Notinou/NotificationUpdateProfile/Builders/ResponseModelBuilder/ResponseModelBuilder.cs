using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.Content)}",c=>null),
                         DestructionSetting.Set($"{nameof(Response.ErrorCode)}",c=>750),
                         DestructionSetting.Set($"{nameof(Response.HasError)}",c=>true),
                    }))
                };

                return theoryData;
            }
        }
    }
}
