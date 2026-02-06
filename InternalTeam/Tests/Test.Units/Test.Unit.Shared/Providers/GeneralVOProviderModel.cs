using System.Collections.Generic;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;

namespace Test.Unit.Shared.Providers
{
    public class GeneralVOProviderModel<TG> : BaseModelGenerator<TG> where TG : class, new()
    {
        private static readonly string ResourceName = "Core";

        private static readonly string GeneralVoCoreResponse = "ge";

        public static TG BuildUnsuccessResponse()
        {
            var rsCode = ProviderHelper.GetRsCode(ResourceName, GeneralVoCoreResponse);

            return BuildCustomizeObject(new List<PropertyDetail>
                   {
                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "rsCode", Value = rsCode }
                   });
        }
    }
}