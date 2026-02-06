using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Safteh.DeleteRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.UnknownError.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>(){
                        DestructionSetting.Set($"{nameof(Response.ResCode)}",c=> 3611),
                        DestructionSetting.Set($"{nameof(Response.ResMessage)}",c=>"شناسه درخواست نمی تواند خالی باشد."),
                        DestructionSetting.Set($"{nameof(Response.Info)}",c=>null)
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new []{ RsCodeResource.UnknownError.ToSafeInt()},
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting> (){
                        DestructionSetting.Set($"{nameof(Response.ResCode)}",c=>3611),
                        DestructionSetting.Set($"{nameof(Response.ResMessage)}",c=>"شناسه درخواست نمی تواند خالی باشد."),
                        DestructionSetting.Set($"{nameof(Response.Info)}",c=>null)
                    }))
                };

                return theoryData;
            }
        }
    }
}
