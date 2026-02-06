using Newtonsoft.Json;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Shared.Providers
{
    public class PodPodium2ProviderModel<T, TR> : BaseModelGenerator<T> where T : class, new() where TR : class, new()
    {
        public T SuccessResponseModel { get; set; }

        public T UnsuccessResponseModel { get; set; }

        public T UnknownErrorCodeModel { get; set; }

        public T UnsuccessDuplicateCodeResponseModel { get; set; }

        public T SuccessFullNullResponseModel { get; set; }

        public T SuccessResponseWithInvalidInnerResultModel { get; set; }

        public static List<T> SuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> UnsuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> NullPerPropertyResponseModels { get; set; }

        public static List<T> NullPerPropertyResponseInnerResultModels { get; set; }

        public static List<T> NullPerPropertyInnerResultWithSuccessResponseModels { get; set; }

        public T BaseModel => GetInitializedObject();

        public PodPodium2ProviderModel()
        {
            UnsuccessDuplicateCodeResponseModel = BuildUnSuccessDuplicateCodes();
            SuccessFullNullResponseModel = BuildSuccessFullNullResponse();
            UnknownErrorCodeModel = BuildUnknowErrorModel();
        }

        public T BuildSuccessResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = ThirdPartyProviderModel<TR>.BuildCustomizeObject(null).ToJson() }
                   });
        }

        public T BuildSuccessResponseWithInnerResult(List<PropertyDetail> innerResultPropertyDetails)
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = ThirdPartyProviderModel<TR>.BuildCustomizeObject(innerResultPropertyDetails).ToJson() }
                   });
        }

        public T BuildUnSuccessResponse(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "true" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = rsCode },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = null }
                   });
        }

        public T BuildUnSuccessResponse()
        {
            return BuildUnSuccessResponse("DgtPodPodiumSource");
        }

        public T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponse("DgtPodPodiumSourceDup");
        }

        public T BuildSuccessFullNullResponse()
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
            TR reposneInnerResult = ThirdParty2ProviderModel<TR>.BuildSuccessModel(null);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = reposneInnerResult.ToJson() }
                   });
        }

        public static List<T> BuildSuccessNullPerPropertyResponse(List<string> ignoreNullProperties, List<PropertyDetail> propertyDetails)
        {
            IgnoreNullProperties.Clear();
            IgnoreNullProperties.AddRange(ignoreNullProperties);
            TR reposneInnerResult = ThirdParty2ProviderModel<TR>.BuildSuccessModel(propertyDetails);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = reposneInnerResult.ToJson() }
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

        public static List<T> BuildNullPerPropertyResponse(List<PropertyDetail> propertyDetails)
        {
            IgnoreNullProperties.Clear();
            var successInnerResult = ThirdParty2ProviderModel<TR>.BuildSuccessModel(propertyDetails);

            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
            {
                new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = successInnerResult.ToJson() }
            });
        }

        public static List<T> BuildNullPerPropertyResponseInnerResult()
        {
            List<T> listModels = new List<T>();
            List<TR> NullPerProperties = ThirdParty2ProviderModel<TR>.BuildNullPerPropertyResponse();

            var successResponse = GetInitializedObject();
            foreach (var item in NullPerProperties)
            {
                var model = GetObject(successResponse, new List<PropertyDetail>
                {
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                    new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = item.ToJson() }
                });

                listModels.Add(JsonConvert.DeserializeObject<T>(model.ToJson()));
            }

            return listModels;
        }

        public static List<T> BuildNullPerPropertyInnerResultWithSuccessResponse()
        {
            return BuildCustomizeNullPerPropertyResponse(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
                   }, new List<string> { "Result.Result", "Result.ResultEmpty", "Result.ResultWhiteSpace" });
        }

        public T BuildSuccessResponseWithInvalidInnerResult()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = RandomGenerator.StringMaker.Get() }
                   });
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
