using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class CorePlatformProviderModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public static T SuccessResponseModel { get; private set; }

        public static T UnsuccessResponseModel { get; set; }

        public static T UnsuccessDuplicateCodeResponseModel { get; set; }

        public static T SuccessFullNullResponseModel { get; set; }

        public static List<T> SuccessNullPerPropertyResponseModels { get; set; }

        public static List<T> UnsuccessNullPerPropertyResponseModels { get; set; }

        public T BaseModel => GetInitializedObject();

        static CorePlatformProviderModel()
        {
            IgnoreNullProperties = new List<string> { "HasError" };
            NullProperties.AddRange(new List<string> { "HasError" });
            SuccessResponseModel = BuildSuccessResponse();
            UnsuccessResponseModel = BuildUnSuccessResponse();
            UnsuccessDuplicateCodeResponseModel = BuildUnSuccessDuplicateCodes();
            SuccessFullNullResponseModel = BuildSuccessFullNullResponse();
            SuccessNullPerPropertyResponseModels = BuildSuccessNullPerPropertyResponse();
            UnsuccessNullPerPropertyResponseModels = BuildUnsuccessNullPerPropertyResponse();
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
            return BuildUnSuccessResponse("PodSiagh");
        }

        public static T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponse("PodSiaghDup");
        }

        public static T BuildSuccessFullNullResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
                                    }, true);
        }

        public static List<T> BuildSuccessNullPerPropertyResponse()
        {
            return BuildNullPerPropertyObjectsList(new List<PropertyDetail>
                   {
                       new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" }
                   });
        }

        public static List<T> BuildUnsuccessNullPerPropertyResponse()
        {
            return BuildNullPerPropertyObjectsListWithProeprties();
        }
    }
}