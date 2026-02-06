using System.ComponentModel;

public enum DetailTypeEnum
{
    [Description("واریز حقوق")] POSA_TRANSACTION_CAUSE_TYPE = 1,
    [Description("امور بیمه خدمات")] IOSP_TRANSACTION_CAUSE_TYPE = 2,
    [Description("امور درمانی")] HIPA_TRANSACTION_CAUSE_TYPE = 3,
    [Description("امور سرمایه گذاری و بورس")] ISAP_TRANSACTION_CAUSE_TYPE = 4,
    [Description("امور ارزی")] FXAP_TRANSACTION_CAUSE_TYPE = 5,
    [Description("تادیه دیون")] DRPA_TRANSACTION_CAUSE_TYPE = 6,
    [Description("امور بازنشستگی")] RTAP_TRANSACTION_CAUSE_TYPE = 7,
    [Description("معاملات")] MPTP_TRANSACTION_CAUSE_TYPE = 8,
    [Description("معاملات اموال غیرمنقول")] IMPT_TRANSACTION_CAUSE_TYPE = 9,
    [Description("مدیریت نقدینگی")] LMAP_TRANSACTION_CAUSE_TYPE = 10,
    [Description("عوارض گمرکی")] CDAP_TRANSACTION_CAUSE_TYPE = 11,
    [Description("تسویه مالیاتی")] TCAP_TRANSACTION_CAUSE_TYPE = 12,
    [Description("سایر خدمات دولتی")] GEAC_TRANSACTION_CAUSE_TYPE = 13,
    [Description("بازپرداخت تسهیلات")] LRPA_TRANSACTION_CAUSE_TYPE = 14,
    [Description("تودیع وثیقه")] CCPA_TRANSACTION_CAUSE_TYPE = 15,
    [Description("هزینه عمومی و امور روزمره")] GPAC_TRANSACTION_CAUSE_TYPE = 16,
    [Description("کمکهای نقدی و خیریه")] CPAC_TRANSACTION_CAUSE_TYPE = 17,
    [Description("خرید کالا")] GPPC_TRANSACTION_CAUSE_TYPE = 18,
    [Description("خرید خدمات")] SPAC_TRANSACTION_CAUSE_TYPE = 19
}