using Digital.Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Shared.Providers
{
    public class ThirdPartyProviderModel<TR> : BaseModelGenerator<TR> where TR : class, new()
    {
        public static TR BuildSuccessModel(List<PropertyDetail> conditions)
        {
            return BuildCustomizeObject(conditions);
        }

        public static TR BuildFullNullResponse()
        {
            return GetObject(GetInitializedObject(), isSetNull: true);
        }
    }

    //Inject ThirdPartyModelProvider
    //public class PudiomModelProvider<T, TR> : BaseModelGenerator<T> where T : class, new()
    //                                                                where TR : class, new()
    //{
    //    static ThirdPartyProviderModel<TR> ThirdPartyModelProvider;
    //    public PudiomModelProvider(ThirdPartyProviderModel<TR> thirdPartyModelProvider)
    //    {
    //        ThirdPartyModelProvider = thirdPartyModelProvider;
    //    }
    //    public static T BuildSuccessResponse(List<PropertyDetail> innerResultDetail)
    //    {
    //        return BuildCustomizeObject(new List<PropertyDetail>
    //                                {
    //                                    new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
    //                                    new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Response.ResponseData.Result", Value = ThirdPartyProviderModel.BuildSuccessModel(innerResultDetail).ToJson()}
    //                                });

    //    }
    //}
}
