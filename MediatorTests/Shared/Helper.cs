using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using Newtonsoft.Json;

namespace MediatorTests.Shared
{
    public static class Helper
    {

        public static void IsRequired(string propertyName, Type classType)
        {
            var propertyInfo = classType.GetProperty(propertyName);
            propertyInfo.Should().BeDecoratedWith<JsonPropertyAttribute>(a => a.Required == Required.Always);
        }

        public static void NonEmptyString(string propertyName, Type classType)
        {
            var propertyInfo = classType.GetProperty(propertyName);
            propertyInfo.Should().BeDecoratedWith<JsonConverterAttribute>(a => a.ConverterParameters.Contains("NonEmptyString"));
        }

        public static void IsOptional(string propertyName, Type classType)
        {
            var propertyInfo = classType.GetProperty(propertyName);
            propertyInfo.Should().NotBeDecoratedWith<JsonPropertyAttribute>(a => a.Required == Required.Always);
        }

        public static IEnumerable<object[]> AsMemberData<T>(this List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
                yield return new object[] { list[i] };
        }

        public static IEnumerable<object[]> AsMemberData<T, TClass>(this List<T> list, TClass instance)
        {
            for (int i = 0; i < list.Count; i++)
                yield return new object[] { list[i], typeof(TClass) };
        }

        public static IEnumerator<object[]> AsMemberData<TType, T>(this Dictionary<TType, List<T>> dictionary)
        {
            foreach (TType key in dictionary.Keys)
                foreach (T value in dictionary[key])
                    yield return new object[] { key, value };

        }
    }

}
