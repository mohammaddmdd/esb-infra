using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Providers;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : CorePayaSatnaProvider<ResponseTest, GeneralVO>
    {
        public ResponseModelBuilder() : base() { }

        static ResponseModelBuilder()
        {
            BuildNullPerProeprties(new List<string> { "RsCode", "RsCodeEmpty", "RsCodeWhiteSpace", "AchAsyncGroupCTServiceVO", "AchAsyncGroupCTServiceVO.SearchAsyncGroupCTServiceVO", "AchAsyncGroupCTServiceVO.SearchAsyncGroupCTServiceVO*" }
            , new List<string> { "RsCode", "RsCodeEmpty", "RsCodeWhiteSpace" });
        }

        public static TheoryData<InputTest> SuccessNullPerPropertyModel
        {
            get
            {
                return SuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.SuccessResult);
            }
        }

        public static TheoryData<InputTest> UnsuccessNullPerPropertyModel
        {
            get
            {
                return UnsuccessNullPerPropertyResponseModels.SetInputTest(RsCodeResource.UnknownError);
            }
        }

        public static TheoryData<InputTest> NullPerPropertyModel
        {
            get
            {
                return NullPerPropertyResponseModels.SetInputTest();
            }
        }

        public static TheoryData<InputTest> SearchAsyncGroupCTServiceVONullOrEmptyModel
        {
            get
            {
                return BuildCustomizeNullPerPropertyResponse(new List<PropertyDetail>
                       {
                           new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = "ACH_01" }
                       }, new List<string> { "AchAsyncGroupCTServiceVO", "AchAsyncGroupCTServiceVO.SearchAsyncGroupCTServiceVO", "AchAsyncGroupCTServiceVO.SearchAsyncGroupCTServiceVO*" }).SetInputTest(RsCodeResource.RecordNotFoundGeneral);
            }
        }
    }
}