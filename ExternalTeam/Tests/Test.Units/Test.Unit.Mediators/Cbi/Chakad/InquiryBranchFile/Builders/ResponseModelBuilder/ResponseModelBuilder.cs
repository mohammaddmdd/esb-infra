//using Xunit;
//using Test.Unit.Shared.Models;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Helpers;
//using System.Collections.Generic;
//using Test.Unit.Shared.Resources;
//using Test.Unit.Shared.Generators;
//using Mediator.Ex.Chakad.InquiryBranchFile.Models.Responses;

//namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.ResponseModelBuilder
//{
//    public class ResponseModelBuilder : BaseResponseModelBuilder
//    {
//        public static TheoryData<InputTest> InvalidModel
//        {
//            get
//            {
//                var theoryData = new TheoryData<InputTest>()
//                {
//                    InputTest.Set(new []
//                    {
//                        RsCodeResource.UnknownError.ToSafeInt()
//                    },
//                    GetDestructObject(ValidSuccessModel, nameof(Response.Status), RandomGenerator.StringMaker.Get())
//                    ),

//                    InputTest.Set(new []
//                    {
//                        RsCodeResource.SuccessResult.ToSafeInt()
//                    },
//                    GetDestructObject(ValidSuccessModel, nameof(Response.PayLoad), null)
//                    ),

//                    InputTest.Set(new []
//                    {
//                        RsCodeResource.UnknownError.ToSafeInt()
//                    },
//                    GetDestructObject(ValidFailedModel, nameof(Response.Status), RandomGenerator.StringMaker.Get())
//                   )
//                };

//                return theoryData;
//            }
//        }

//        private static string GetDestructObject(Response response, string name, object data)
//        {
//            return DestructionHelper.DestructObject(response, new List<DestructionSetting>()
//                    {
//                         DestructionSetting.Set($"{name}",c=>data),
//                    });
//        }
//    }
//}
