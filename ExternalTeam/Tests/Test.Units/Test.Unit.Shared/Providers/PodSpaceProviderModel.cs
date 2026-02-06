using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Test.Unit.Shared.Providers
{
    public class PodSpaceProviderModel<T> : BaseModelGenerator<T> where T : class, new()
    {
        public T FullResponseModel { get; private set; }

        public PodSpaceProviderModel()
        {
            FullResponseModel = BuildFullResponseModel();
        }

        /// <summary>
        /// در این سرویس دهنده شرط موفق و ناموفق بودن با بررسی statusCode ریسپانس مشخص میشود
        /// در برخی مدیتورها هم ساختار مدل در شرط موفق نداریم و خروجی از نوع فایل می باشد
        /// </summary>
        /// <returns></returns>
        public static T BuildFullResponseModel()
        {
            return GetInitializedObject();
        }

        public static T BuildFullNullResponse()
        {
            return GetObject(GetInitializedObject(), isSetNull: true);
        }

        public static T BuildUnSuccessDuplicateCodes()
        {
            var rsCode = ProviderHelper.GetErrorCode("DgtPodSpaceSourceDup");

            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.NullableLong, Name = "Status", Value = rsCode }
                                    });
        }
    }
}
