using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models.ResponseModels;
using Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static ResponseTest UnsuccessModel { get; }

        public static ResponseTest UnsuccessWithDuplicateCodeModel { get; }

        public static ResponseTest UnsuccessNotExistErrorCodeModel { get; }

        static ResponseModelBuilder()
        {
            UnsuccessModel = BuildUnsuccessModel();
            UnsuccessWithDuplicateCodeModel = BuildUnsuccessWithDuplicateCodeModel();
            UnsuccessNotExistErrorCodeModel = BuildUnsuccessNotExistErrorCodeModel();
        }

        public static TheoryData<InputTest> SuccessConditionsModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                   InputTest.Set(new [] { RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildSuccessEmptyContentListModel().ToJson()),
                   InputTest.Set(new [] { RsCodeResource.RecordNotFoundGeneral.ToSafeInt() }, BuildSuccessNullContentModel().ToJson()),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> SuccessNullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessBaseNullModel().ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessNullSecondaryProfilesListModel().ToJson()),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildSuccessEmptySecondaryProfilesListModel().ToJson())
                };

                return theoryData;
            }
        }

        private static ResponseTest BuildUnsuccessModel()
        {
            return new ResponseTest
            {
                HasError = true,
                ErrorCode = PodNotinouErrorCode.EndpointServiceDown,
                ErrorDescription = RandomGenerator.StringMaker.Get()
            };
        }

        private static ResponseTest BuildSuccessNullContentModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success
            };
        }

        private static ResponseTest BuildUnsuccessNotExistErrorCodeModel()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = PodNotinouErrorCode.NotExistErrorCode,
                ErrorDescription = RandomGenerator.StringMaker.Get()
            };
        }

        private static ResponseTest BuildUnsuccessWithDuplicateCodeModel()
        {
            return new ResponseTest()
            {
                HasError = true,
                ErrorCode = PodNotinouErrorCode.EndpointServiceDown,
                ErrorDescription = RandomGenerator.StringMaker.Get()
            };
        }

        private static ResponseTest BuildSuccessEmptyContentListModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success,
                Content = new List<ResponseContentTest>()
            };
        }

        private static ResponseTest BuildSuccessNullSecondaryProfilesListModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success,
                Content = new List<ResponseContentTest>
                {
                    new ResponseContentTest()
                }
            };
        }

        private static ResponseTest BuildSuccessEmptySecondaryProfilesListModel()
        {
            return new ResponseTest()
            {
                HasError = false,
                ErrorCode = PodNotinouErrorCode.Success,
                Content = new List<ResponseContentTest>
                {
                    new ResponseContentTest
                    {
                        SecondaryProfiles = new List<ResponseSecondaryProfilesTest>()
                    }
                }
            };
        }
    }
}