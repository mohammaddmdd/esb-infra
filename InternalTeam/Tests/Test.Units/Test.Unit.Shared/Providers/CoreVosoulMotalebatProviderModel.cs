using System.Collections.Generic;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;

namespace Test.Unit.Shared.Providers
{
    internal class CoreVosoulMotalebatProvider<T> : BaseModelGenerator<T> where T : class, new()
    {
        public T SuccessModel { get; private set; }

        public T UnSuccessModel { get; private set; }

        public T UnSuccessGeneralVoModel { get; private set; }

        private static readonly string ResourceName = "Core";

        private static readonly string PrefixCoreResponse = "dc";

        private static readonly string GeneralVoCoreResponse = "ge";

        private static readonly List<string> SuccessCoreRsCodes = new List<string>() { $"dc_00" , $"dc_01" };


        public CoreVosoulMotalebatProvider()
        {
            SuccessModel = BuildSuccessResponse();
            UnSuccessModel = BuildUnSuccessResponse();
            UnSuccessGeneralVoModel = BuildUnSuccessGeneralVoModel();

        }
        public static T BuildSuccessResponse()
        {
            string SuccessProviderCode = $"dc_0{RandomGenerator.IntegerMaker.Get(0, 1)}";
            return BuildCustomizeObject(new List<PropertyDetail>
                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = SuccessProviderCode}
                                    });

        }

        public static T BuildUnSuccessResponse()
        {

            var rsCode = ProviderHelper.GetRsCode(ResourceName, PrefixCoreResponse, SuccessCoreRsCodes);

            return BuildCustomizeObject(new List<PropertyDetail>                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "RsCode", Value = rsCode }
                                    });
        }
        public static T BuildUnSuccessGeneralVoModel()
        {
            var rsCode = ProviderHelper.GetRsCode(ResourceName, GeneralVoCoreResponse);

            return BuildCustomizeObject(new List<PropertyDetail>                                    {
                                        new PropertyDetail() { DataType = ObjectGeneratorDataType.String, Name = "rsCode", Value = rsCode }
                                    });
        }

    }
}
