using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class PodNotinouProviderModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public T SuccessModel { get; private set; }

        public T UnSuccessModel { get; private set; }

        public T BaseModel => GetInitializedObject();

        public PodNotinouProviderModel()
        {
            SuccessModel = BuildSuccessResponse();
            UnSuccessModel = BuildUnSuccessResponse();
        }

        public static T BuildSuccessResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" }
                                    });
        }

        public static T BuildFullNullResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = "0" }
                                    }, true);
        }

        public static T BuildUnSuccessResponse()
        {
            return BuildUnSuccessResponse("PodNotinou");
        }

        public static T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponse("PodNotinouDup");
        }

        private static T BuildUnSuccessResponse(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "true" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "ErrorCode", Value = rsCode }
                                    });
        }
    }
}