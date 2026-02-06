using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum MediatorStepKind
    {
        [Description("استاندارد")]
        Standard = 0,
        [Description("فراخوانی داخلی")]
        SelfCallEsb = 1,
        [Description("نگاشت متغیر")]
        AutoServicePropMapping = 2,
        [Description("نگاشت داده")]
        AutoServiceDataMapping = 3,
        [Description("تصمیم‌گیری")]
        AutoServiceDecision = 4,
    }
    public enum ApiStepOperationKind
    {
        [Description("استاندارد")]
        Standard = 0,
        [Description("پیش پردازش سرویس")]
        PreApiOperation = 1,
        [Description("پس پردازش سرویس")]
        PostApiOperation = 2,
        [Description("پیش پردازش ورودی مدیاتور")]
        PreInflowOperation = 3,
        [Description("پس پردازش ورودی مدیاتور")]
        PostInflowOperation = 4,
        [Description("پیش پردازش خروجی مدیاتور")]
        PreOutflowOperation = 5,
        [Description("پس پردازش خروجی مدیاتور")]
        PostOutflowOperation = 6,
        [Description("پردازش ورودی مدیاتور")]
        InFlow = 7,
        [Description("پردازش درخواست توسط سرویس دهنده")]
        EndPoint = 8,
        [Description("پردازش خروجی مدیاتور")]
        OutFlow = 9,
    }
}