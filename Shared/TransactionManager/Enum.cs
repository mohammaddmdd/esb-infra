using System.ComponentModel;

namespace TransactionManager
{
    public enum TransState
    {
        [Description("ثبت اولیه")]
        Initiate = -2,

        [Description("ثبت ثانویه")]
        ReInitiate = -1,
        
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

        [Description("درحال تایید")]
        VerifyPending = 6,

        [Description("مغایرت")]
        Contradiction = 8,

        [Description("مغایرت دیتا با تراکنش اصلی")]
        DataContradiction =9
    }
}
