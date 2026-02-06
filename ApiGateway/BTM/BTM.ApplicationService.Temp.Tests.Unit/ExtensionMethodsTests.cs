using FluentAssertions;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using System;
using System.Collections.Generic;
using Xunit;

namespace BTM.ApplicationService.Temp.Tests.Unit
{
    public class ExtensionMethodsTests
    {
        [Fact]
        public void Generic_JsonDeserialize_Should_Deserialize_string_to_appropriate_Object()
        {
            var objectAsString = @"[{""TransactionCode"":123,""SerialNumber"":10014,""TransactionKind"":20005}]";
            var obj = objectAsString.JsonDeserialize<List<SampleTansaction>>();

            var expectedObject = new List<SampleTansaction>()
            {
                new SampleTansaction
                {
                    TransactionCode = 123,
                    SerialNumber = 10014,
                    TransactionKind = 20005,
                }
            };

            obj.Should().BeEquivalentTo(expectedObject);
        }

        [Fact]
        public void Given_Generic_JsonDeserialize_Called_with_Bad_Formatt_Datat_then_it_Should_throw_JsonSerializationException()
        {
            var objectAsString = @"{""TransactionCode"":123,""SerialNumber"":10014,""TransactionKind"":20005}";

            Action act = () => objectAsString.JsonDeserialize<List<SampleTansaction>>();

            act.Should().Throw<JsonSerializationException>();
        }
    }
}
