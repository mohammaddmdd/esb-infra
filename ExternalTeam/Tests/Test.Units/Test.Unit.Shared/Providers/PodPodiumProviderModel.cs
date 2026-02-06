using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Test.Unit.Shared.Providers
{                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           
    public class PodPodiumProviderModel<T, TR> : BaseModelGenerator<T> where T : class, new()
                                                                    where TR : class, new()
    {
        public static T BuildSuccessResponse(List<PropertyDetail> innerResultDetail)
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = ThirdPartyProviderModel<TR>.BuildSuccessModel(innerResultDetail).ToJson()}
                                    });
        }

        public static T BuildConditionalInnerResultResponse(string innerResult)
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value = innerResult}
                                    });
        }

        public static T BuildFullNullResponse()
        {
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.Bool, Name = "HasError", Value = "false" },
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "Result.Result", Value =ThirdPartyProviderModel<TR>.BuildFullNullResponse().ToJson()}
                                    }, true);
        }
    }
}
