using System.ComponentModel;

namespace ServiceBus.Dashboard.Api.SharedModel.Security;

public enum AccessType
{
    CRUD = 1,
    RU = 2,
    Specific = 3,
}

public enum AccessGroupType
{
    [Description("ماژول")]
    Module,
    [Description("سرویس ماژول")]
    ModuleApi,
    [Description("گام سرویس")]
    ModuleApiStep,
    [Description("دسترسی")]
    Access,
    [Description("قوانین کسب و کار")]
    BusinessRule,
    [Description("اطلاعات پایه")]
    BaseInfo,
    [Description("سرویس گیرندگان")]
    Clients,
    [Description("دسترسی سرویس")]
    Subscriptions,
    [Description("مدیاتور")]
    Mediator,
    [Description("استقرار")]
    Deployment,
    [Description("مغایرت گیری")]
    Contradiction,
    [Description("کنترل پایداری (CircuitBreaker)")]
    CircuitBreaker,
    [Description("داشبورد")]
    Dashboard,
	[Description("تاریخچه تغییرات")]
	History,
}

public static class EnumExtensions
{
    public static string ToDescriptionString(this AccessGroupType val)
    {
        DescriptionAttribute[] attributes = (DescriptionAttribute[])val
           .GetType()
           .GetField(val.ToString())
           .GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : string.Empty;
    }
}