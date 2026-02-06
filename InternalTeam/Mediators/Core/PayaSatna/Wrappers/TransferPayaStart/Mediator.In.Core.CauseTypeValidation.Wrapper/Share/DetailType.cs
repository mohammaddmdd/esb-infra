using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.CauseTypeValidation.Wrapper.Share
{
    public enum DetailTypeEnum
    {
        [Description("واریز حقوق")] POSA = 1,
        [Description("امور بیمه خدمات")] IOSP = 2,
        [Description("امور درمانی")] HIPA = 3,
        [Description("امور سرمایه گذاری و بورس")] ISAP = 4,
        [Description("امور ارزی")] FXAP = 5,
        [Description("تادیه دیون")] DRPA = 6,
        [Description("امور بازنشستگی")] RTAP = 7,
        [Description("معاملات")] MPTP = 8,
        [Description("معاملات اموال غیرمنقول")] IMPT = 9,
        [Description("مدیریت نقدینگی")] LMAP = 10,
        [Description("عوارض گمرکی")] CDAP = 11,
        [Description("تسویه مالیاتی")] TCAP = 12,
        [Description("سایر خدمات دولتی")] GEAC = 13,
        [Description("بازپرداخت تسهیلات")] LRPA = 14,
        [Description("تودیع وثیقه")] CCPA = 15,
        [Description("هزینه عمومی و امور روزمره")] GPAC = 16,
        [Description("کمکهای نقدی و خیریه")] CPAC = 17,
        [Description("خرید کالا")] GPPC = 18,
        [Description("خرید خدمات")] SPAC = 19
    }
}
