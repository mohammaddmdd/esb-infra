using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Shared.Providers
{
    public class SsoProvider<T> : BaseModelGenerator<T> where T : class, new()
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

        public SsoProvider()
        {
            SuccessResponseModel = BuildSuccessResponse();
            UnsuccessResponseModel = BuildUnSuccessResponse();
            UnsuccessDuplicateCodeResponseModel = BuildUnSuccessDuplicateCodes();
            SuccessFullNullResponseModel = BuildSuccessFullNullResponse();
            UnknownErrorCodeModel = BuildUnknowErrorModel();
        }

        public static void BuildNullPerProeprties()
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(new List<string> { "RsCode" });
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(new List<string> { "RsCode" });
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
        }

        public static void BuildNullPerProeprties(List<string> ignoreNullProperties, List<string> nullProperties)
        {
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse(ignoreNullProperties);
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse(nullProperties);
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
        }

        public T BuildSuccessResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorMessage.Message", Value = "" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = "4000" }
                                    });
        }

        public T BuildUnSuccessResponse(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorMessage.Message", Value = "" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = rsCode }
                                    });
        }

        public T BuildUnSuccessResponseDup(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>
                                    {                                        
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = rsCode }
                                    });
        }

        public T BuildUnSuccessResponse()
        {
            return BuildUnSuccessResponse("SSO");
        }

        public T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponseDup("SSODup");
        }

        public T BuildSuccessFullNullResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorMessage.Message", Value = "" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = "4000" }
                                    }, true);
        }

        public static List<T> BuildSuccessNullPerPropertyResponse(List<string> ignoreNullProperties)
        {
            IgnoreNullProperties.Clear();
            IgnoreNullProperties.AddRange(ignoreNullProperties);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                        {
                            new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorMessage.Message", Value = "" },
                            new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = "4000" }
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
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Int, Name = "RsCode", Value = RandomGenerator.StringMaker.GetNumeric(5) }
                                    });
        }
    }
}
