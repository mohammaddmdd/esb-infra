using System.Collections.Generic;

namespace ScenarioGenerator.Providers
{
    internal static class OutFlowProvider
    {
        public static IDictionary<string, string> Notinou = new Dictionary<string, string>() {
            { "SuccessConditions", "HttpStatusCode" },
            { "SuccessConditionValues", "Range 200" } };

        public static IDictionary<string, string> SSO = new Dictionary<string, string>() {
            { "SuccessConditions", "HttpStatusCode" },
            { "SuccessConditionValues", "200" } };

        public static IDictionary<string, string> CorePlatform = new Dictionary<string, string>() {
            { "SuccessConditions", "hasError" },
            { "SuccessConditionValues", "false" } };

        public static IDictionary<string, string> Medad = new Dictionary<string, string>() {
            { "SuccessConditions", "HttpStatusCode" },
            { "SuccessConditionValues", "Range 200" } };


        public static IDictionary<string, string> TelephoneBank = new Dictionary<string, string>() {
            { "SuccessConditions", "success" },
            { "SuccessConditionValues", "true" } };

        public static IDictionary<string, string> CbiLoan = new Dictionary<string, string>() {
            { "SuccessConditions", "CustomerReceptionResult" },
            { "SuccessConditionValues", "0" } };
    }
}