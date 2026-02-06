namespace Mediator.BusinessRule.WebService
{
    public static class MediatorConsts
    {
        public const string ServiceUrl = "/api/BusinessRules/WebService/";
        public const string DashboradApiToken = "DashboradApiToken";
        public const string GetTemplates = "GetTemplates";
        public const string GetBusinessRules = "GetBusinessRules";
        public const string AddBusinessRule = "AddBusinessRule";
        public const string EditBusinessRule = "EditBusinessRule";
        public const string DeleteBusinessRule = "DeleteBusinessRule";
        public const string GetBusinessRuleItems = "GetBusinessRuleItems";
        public const string AddBusinessRuleItem = "AddBusinessRuleItem";
        public const string EditBusinessRuleItem = "EditBusinessRuleItem";
        public const string EditBusinessRuleItemMetaData = "EditBusinessRuleItemMetaData";
        public const string DeleteBusinessRuleItem = "DeleteBusinessRuleItem";
        public const string Internal = "Internal";
        public const string ServiceOriented = "ServiceOriented";
        public const string OutPut = "OutPut";
        public const string OutPutFilter = "OutPutFilter";
        public const string GuidError = @"NonEmptyString;Regex(^(\{{0,1}([0-9a-fA-F]){8}-([0-9a-fA-F]){4}-([0-9a-fA-F]){4}-([0-9a-fA-F]){4}-([0-9a-fA-F]){12}\}{0,1}$)=>1650";
    }

}
