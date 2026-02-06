using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class CorePlatform2ProviderModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public T SuccessResponseModel { get; set; }

        public T UnsuccessResponseModel { get; set; }

        public T UnknownErrorCodeModel { get; set; }

        public T UnsuccessDuplicateCodeResponseModel { get; set; }

        public T SuccessFullNullResponseModel { get; set; }

        public static List<T> SuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> UnsuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> NullPerPropertyResponseModels { get; set; }

        public T BaseModel => GetInitializedObject();

        public CorePlatform2ProviderModel()
        {
            SuccessResponseModel = BuildSuccessResponse();
            UnsuccessResponseModel = BuildUnSuccessResponse();
            UnsuccessDuplicateCodeResponseModel = BuildUnSuccessDuplicateCodes();
            SuccessFullNullResponseModel = BuildSuccessFullNullResponse();
            UnknownErrorCodeModel = BuildUnknowErrorModel();
        }

        public static void BuildNullPerProeprties()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "HasError" });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "HasError" });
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
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
                                    });
        }

        public static T BuildUnSuccessResponse(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "true" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = rsCode }
                                    });
        }

        public static T BuildUnSuccessResponse()
        {
            return BuildUnSuccessResponse("DgtPodCorePlatformSource");
        }

        public static T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponse("DgtPodCorePlatformSourceDup");
        }

        public static T BuildSuccessFullNullResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
                                    }, true);
        }

        public static List<T> BuildSuccessNullPerPropertyResponse(List<string> ignoreNullProperties)
        {
            IgnoreNullProperties.Clear();
            IgnoreNullProperties.AddRange(ignoreNullProperties);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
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

        public T BuildUnknowErrorModel()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "true" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = RandomGenerator.StringMaker.GetNumeric(6) }
                                    });
        }
    }
}