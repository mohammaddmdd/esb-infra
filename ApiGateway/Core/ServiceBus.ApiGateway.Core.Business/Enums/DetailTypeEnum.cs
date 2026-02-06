using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum DetailTypeEnum
    {
        [Description("تادیه دیون")] DRPA = 1,
        [Description("واریز حقوق")] POSA,
        [Description("امور بیمه خدمات")] IOSP,
        [Description("امور درمانی")] HIPA,
        [Description("امور سرمایه گذاری و بورس")] ISAP,
        [Description("امور ارزی")] FXAP,
        [Description("امور بازنشستگی")] RTAP,
        [Description("معاملات")] MPTP,
        [Description("معاملات اموال غیرمنقول")] IMPT,
        [Description("مدیریت نقدینگی")] LMAP,
        [Description("عوارض گمرکی")] CDAP,
        [Description("تسویه مالیاتی")] TCAP,
        [Description("سایر خدمات دولتی")] GEAC,
        [Description("بازپرداخت تسهیلات")] LRPA,
        [Description("تودیع وثیقه")] CCPA,
        [Description("هزینه عمومی و امور روزمره")] GPAC,
        [Description("کمکهای نقدی و خیریه")] CPAC,
        [Description("خرید کالا و خدمات")] GASP,
        [Description("سایر امور")] FRTX
    }
}
