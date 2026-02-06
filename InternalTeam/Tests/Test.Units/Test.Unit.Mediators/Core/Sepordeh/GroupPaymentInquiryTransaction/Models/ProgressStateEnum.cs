using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiryTransaction.Models
{
    public enum ProgressStateEnum
    {
        [Description("جدید")]
        New,
        [Description("آپلود انجام شد")]
        FileUploaded,
        [Description("اعتبارسنجی اولیه با موفقیت انجام شد")]
        ChecksumCompleted,
        [Description("استعلام اولیه پرداخت گروهی مرحله 1 موفق")]
        InquirySuccessStep1,
        [Description("استعلام اولیه پرداخت گروهی مرحله 2 موفق")]
        InquiryCompleted,
        [Description("اطلاع رسانی به مشتری انجام شد")]
        CallBackToUser
    }
}
