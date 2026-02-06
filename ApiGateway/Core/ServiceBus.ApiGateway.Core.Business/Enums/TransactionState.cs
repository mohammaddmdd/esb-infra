using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum TransactionState
    {
        [Description("در حال اجرا")]
        InProgress = 0,

        [Description("موفق")]
        Success = 1,

        [Description("ناموفق")]
        Failed = 2,

        [Description("در حال ریورس")]
        Reversing = 3,

        [Description("ریورس شده")]
        Reversed = 4,

        [Description("تایید شده")]
        Verified = 5,

        [Description("نامشخص")]
        Unkown = 6,

        [Description("اولیه")]
        Initial = 7,

        [Description("مغایرت")]
        Contradiction = 8,

        [Description("در حال تایید")]
        VerifyPending = 9
    }
}