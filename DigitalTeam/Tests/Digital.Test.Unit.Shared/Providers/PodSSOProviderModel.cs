using Digital.Test.Unit.Shared.Enums;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class PodSSOProviderModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public T FullResponseModel { get; private set; }
        public T UnsuccessResponseModel { get; set; }
        public T UnknownErrorCodeModel { get; set; }
        public T UnsuccessDuplicateCodeResponseModel { get; set; }
        public static List<T> NullPerPropertyResponseModels { get; set; }

        public PodSSOProviderModel()
        {
            UnknownErrorCodeModel = BuildUnknowErrorModel();
            UnsuccessResponseModel = BuildUnSuccessResponse();
            FullResponseModel = BuildFullResponse();
            UnsuccessDuplicateCodeResponseModel = BuildUnSuccessDuplicateCodes();
        }

        /// <summary>
        /// در این سرویس دهنده شرط موفق و ناموفق بودن با بررسی statusCode ریسپانس مشخص میشود
        /// در برخی مدیتورها هم ساختار مدل در شرط موفق نداریم و خروجی از نوع فایل می باشد
        /// </summary>
        public static T BuildFullResponse()
        {
            return GetInitializedObject();
        }

        public static T BuildFullNullResponse()
        {

            return GetObject(GetInitializedObject(), isSetNull: true); // BuildCustomizeObject(new List<PropertyDetail>(), true);
        }

        public T BuildUnSuccessResponse(string sourceName)
        {
            var rsCode = ProviderHelper.GetErrorCode(sourceName);

            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Error", Value = rsCode }
                                    });
        }

        public T BuildUnSuccessDuplicateCodes()
        {
            return BuildUnSuccessResponse("DgtPodSSOSourceDup");
        }

        public T BuildUnSuccessResponse()
        {
            return BuildUnSuccessResponse("DgtPodSSOSource");
        }

        public T BuildUnknowErrorModel()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Error", Value = RandomGenerator.StringMaker.GetNumeric(6) }
                                    });
        }

        public static List<T> BuildNullPerPropertyResponse()
        {
            IgnoreNullProperties.Clear();

            return BuildNullPerPropertyObjectsList();
        }

        public static void BuildNullPerProeprties()
        {
            NullPerPropertyResponseModels = BuildNullPerPropertyResponse();
        }
    }
}