using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class ThirdParty2ProviderModel<TR> : BaseModelGenerator<TR> where TR : class, new()
    {
        public static TR BuildSuccessModel(List<PropertyDetail> conditions)
        {
            return BuildCustomizeObject(conditions);
        }

        public static TR BuildFullNullResponse()
        {
            return GetObject(GetInitializedObject(), isSetNull: true);
        }

        public static List<TR> BuildNullPerPropertyResponse()
        {
            IgnoreNullProperties.Clear();

            return BuildNullPerPropertyObjectsList();
        }
    }
}