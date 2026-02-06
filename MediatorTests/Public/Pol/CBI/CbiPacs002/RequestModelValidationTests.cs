using MediatorTests.Public.Pol.CBI.CbiPacs002.Helpers;
using MediatorTests.Shared;
using System;
using Xunit;

namespace MediatorTests.Public.Pol.CBI.CbiPacs002
{
    public class RequestModelValidationTests
    {
        [Theory]
        [ClassData(typeof(RequestModel_RequiredProperties_Extractor))]
        public void RequestModel_IsRequired(Type type, string propertyName)
        {
            Helper.IsRequired(propertyName, type);
        }

        [Theory]
        [ClassData(typeof(RequestModel_NonEmptyString_PropertiesExtractor))]
        public void RequestModel_NonEmptyString(Type type, string propertyName)
        {
            Helper.NonEmptyString(propertyName, type);
        }

        [Theory]
        [ClassData(typeof(RequestModel_OptionalProperties_Extractor))]
        public void RequestModel_Optional(Type type, string propertyName)
        {
            Helper.IsOptional(propertyName, type);
        }

    }
}
