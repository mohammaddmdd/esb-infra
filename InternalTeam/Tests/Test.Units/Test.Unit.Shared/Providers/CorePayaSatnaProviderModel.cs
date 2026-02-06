using System.Collections.Generic;
using System.Linq;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;

namespace Test.Unit.Shared.Providers
{
    public class CorePayaSatnaProvider<T, TG> : BaseModelGenerator<T> where T : class, new() where TG : class, new()
    {
        public T SuccessResponseModel { get; set; }

        public T UnsuccessResponseModel { get; set; }

        public TG UnsuccessGeneralVoResponseModel { get; set; }

        public T UnknownErrorCodeModel { get; set; }

        public T UnsuccessDuplicateCodeResponseModel { get; set; }

        public static List<T> SuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> UnsuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> NullPerPropertyResponseModels { get; set; }

        public T BaseModel => GetInitializedObject();

        private static readonly string ResourceName = "Core";

        private static readonly string PrefixCoreResponse = "ach";

        private static readonly string GeneralVoCoreResponse = "ge";

        private static readonly List<string> SuccessCoreRsCodes = new List<string>() { "ACH_01" };

        public CorePayaSatnaProvider()
        {
            SuccessResponseModel = BuildSuccessResponse();
            UnsuccessResponseModel = BuildUnsuccessResponse();
            UnknownErrorCodeModel = BuildUnknowErrorModel();
            UnsuccessDuplicateCodeResponseModel = BuildUnsuccessDuplicateCodes();
            UnsuccessGeneralVoResponseModel = GeneralVOProviderModel<TG>.BuildUnsuccessResponse();
        }

        public static void BuildNullPerProeprties()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "RsCode", "RsCodeEmpty", "RsCodeWhiteSpace" });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "RsCode", "RsCodeEmpty", "RsCodeWhiteSpace" });
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
        }

        public static void BuildNullPerProeprties(List<string> ignoreNullProperties, List<string> nullProperties)
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(ignoreNullProperties);
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(nullProperties);
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
        }

        public static T BuildSuccessResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = SuccessCoreRsCodes.First() }
                   });
        }

        public T BuildUnsuccessDuplicateCodes()
        {
            var rsCode = ProviderHelper.GetRsCode(ResourceName, PrefixCoreResponse, SuccessCoreRsCodes);

            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = rsCode }
                   });
        }

        public static T BuildUnsuccessResponse()
        {
            var rsCode = ProviderHelper.GetRsCode(ResourceName, PrefixCoreResponse, SuccessCoreRsCodes);

            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = rsCode }
                   });
        }

        public T BuildUnknowErrorModel()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "rsCode", Value = RandomGenerator.StringMaker.GetNumeric(6) }
                   });
        }

        public static List<T> BuildSuccessNullPerPropertyResponse(List<string> ignoreNullProperties)
        {
            IgnoreNullProperties.Clear();
            IgnoreNullProperties.AddRange(ignoreNullProperties);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                   {
                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = SuccessCoreRsCodes.First() }
                   });
        }

        public static List<T> BuildUnsuccessNullPerPropertyResponse(List<string> nullProperties)
        {
            NullProperties.Clear();
            NullProperties.AddRange(nullProperties);

            return BuildNullPerPropertyObjectsListWithProeprties();
        }

        public static List<T> BuildCustomizeNullPerPropertyResponse(List<PropertyDetail> propertyDetails, List<string> nullProperties)
        {
            NullProperties.Clear();
            NullProperties.AddRange(nullProperties);

            return BuildNullPerPropertyObjectsListWithProeprties(propertyDetails);
        }

        public static List<T> BuildNullPerPropertyResponse()
        {
            IgnoreNullProperties.Clear();

            return BuildNullPerPropertyObjectsList();
        }
    }
}