using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Ipg.CardAuthenticateFromSwitch.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder: BaseResponseModelBuilder
    {        
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.IncorrectCardNumber.ToSafeInt() },
                    DestructionHelper.DestructXml(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("<soap:Envelope>.<soap:Body>.CardAuthenticateFromSwitchResponse.CardAuthenticateFromSwitchResult.IsSuccess",c => false),
                         DestructionSetting.Set("<soap:Envelope>.<soap:Body>.CardAuthenticateFromSwitchResponse.CardAuthenticateFromSwitchResult.Message",c => "اطلاعات کارت وارد شده نامعتبر است</"),
                         DestructionSetting.Set("<soap:Envelope>.<soap:Body>.CardAuthenticateFromSwitchResponse.CardAuthenticateFromSwitchResult.Result",c => "IncorrectCardNumber"),
                    }))                                     
                };

                return theoryData;
            }
        }        
    }
}
