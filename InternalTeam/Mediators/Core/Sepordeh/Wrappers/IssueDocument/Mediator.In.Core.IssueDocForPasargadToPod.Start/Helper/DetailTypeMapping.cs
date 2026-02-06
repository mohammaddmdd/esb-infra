using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Helper
{
    internal static class DetailTypeMapping
    {
        internal static string MapToPodDetails(string detailType)
        {
            var detail = Enum.TryParse<DetailTypeEnumNew>(detailType.ToUpperInvariant(), out var _detailType) ? _detailType.ToString() : "GPAC";
            switch (detail.ToUpper())
            {
                case ("POSA"):
                    return "DETAIL_TYPE_DEPOSIT_SALARY";
                case "IOSP":
                    return "DETAIL_TYPE_INSURANCE_SERVICE_AFFAIR";
                case "HIPA":
                    return "DETAIL_TYPE_HEALTH_AFFAIR";
                case "ISAP":
                    return "DETAIL_TYPE_STOCK_INVESTMENT_AFFAIR";
                case "FXAP":
                    return "DETAIL_TYPE_CURRENCY_AFFAIRS";
                case "DRPA":
                    return "DETAIL_TYPE_BILL_DEBT_PAYMENT";
                case "RTAP":
                    return "DETAIL_TYPE_PENSION_AFFAIRS";
                case "MPTP":
                    return "DETAIL_TYPE_MOVABLE_PROPERTY_TRANSACTIONS";
                case "IMPT":
                    return "DETAIL_TYPE_REAL_ESTATE_TRANSACTIONS";
                case "LMAP":
                    return "DETAIL_TYPE_MANAGE_LIQUIDITY";
                case "CDAP":
                    return "DETAIL_TYPE_CUSTOMS_DUTIES";
                case "TCAP":
                    return "DETAIL_TYPE_TAX_SETTLEMENT";
                case "GEAC":
                    return "DETAIL_TYPE_OTHER_GOVERNMENT_SERVICES";
                case "LRPA":
                    return "DETAIL_TYPE_LOAN_REPAYMENT";
                case "CCPA":
                    return "DETAIL_TYPE_DEPOSIT_OF_ASSURANCE";
                case "GPAC":
                    return "DETAIL_TYPE_GENERAL_COST";
                case "CPAC":
                    return "DETAIL_TYPE_CHARITABLE_DONATIONS";
                case "GPPC":
                    return "DETAIL_TYPE_BUY_COMMODITY";
                case "SPAC":
                    return "DETAIL_TYPE_BUY_SERVICES";
                case "NOTINCLUDEDCONFORMINGNOTIFIEDCRITERIA":
                    return "DETAIL_TYPE_NOT_INCLUDED_CONFORMING_NOTIFIED";
                default:
                    return "DETAIL_TYPE_GENERAL_COST";
            }

        }
        public static string MapToCoreDetails(string detailType)
        {
            switch (detailType.ToUpper())
            {
                case ("POSA"):
                    return "POSA_TRANSACTION_CAUSE_TYPE";
                case "IOSP":
                    return "IOSP_TRANSACTION_CAUSE_TYPE";
                case "HIPA":
                    return "HIPA_TRANSACTION_CAUSE_TYPE";
                case "ISAP":
                    return "ISAP_TRANSACTION_CAUSE_TYPE";
                case "FXAP":
                    return "FXAP_TRANSACTION_CAUSE_TYPE";
                case "DRPA":
                    return "DRPA_TRANSACTION_CAUSE_TYPE";
                case "RTAP":
                    return "RTAP_TRANSACTION_CAUSE_TYPE";
                case "MPTP":
                    return "MPTP_TRANSACTION_CAUSE_TYPE";
                case "IMPT":
                    return "IMPT_TRANSACTION_CAUSE_TYPE";
                case "LMAP":
                    return "LMAP_TRANSACTION_CAUSE_TYPE";
                case "CDAP":
                    return "CDAP_TRANSACTION_CAUSE_TYPE";
                case "TCAP":
                    return "TCAP_TRANSACTION_CAUSE_TYPE";
                case "GEAC":
                    return "GEAC_TRANSACTION_CAUSE_TYPE";
                case "LRPA":
                    return "LRPA_TRANSACTION_CAUSE_TYPE";
                case "CCPA":
                    return "CCPA_TRANSACTION_CAUSE_TYPE";
                case "GPAC":
                    return "GPAC_TRANSACTION_CAUSE_TYPE";
                case "CPAC":
                    return "CPAC_TRANSACTION_CAUSE_TYPE";
                case "GPPC":
                    return "GPPC_TRANSACTION_CAUSE_TYPE";
                case "SPAC":
                    return "SPAC_TRANSACTION_CAUSE_TYPE";
                case "NOTINCLUDEDCONFORMINGNOTIFIEDCRITERIA":
                    return "NotIncludedConformingNotifiedCriteria";
                default:
                    return "GPAC_TRANSACTION_CAUSE_TYPE";
            }

        }


        public enum DetailTypeEnumNew
        {
            [Description("واریز حقوق")]
            POSA = 1,
            [Description("امور بیمه خدمات")]
            IOSP = 2,
            [Description("امور درمانی")]
            HIPA = 3,
            [Description("امور سرمایه گذاری و بورس")]
            ISAP = 4,
            [Description("امور ارزی")]
            FXAP = 5,
            [Description("تادیه دیون")]
            DRPA = 6,
            [Description("امور بازنشستگی")]
            RTAP = 7,
            [Description("معاملات")]
            MPTP = 8,
            [Description("معاملات اموال غیرمنقول")]
            IMPT = 9,
            [Description("مدیریت نقدینگی")]
            LMAP = 10,
            [Description("عوارض گمرکی")]
            CDAP = 11,
            [Description("تسویه مالیاتی")]
            TCAP = 12,
            [Description("سایر خدمات دولتی")]
            GEAC = 13,
            [Description("بازپرداخت تسهیلات")]
            LRPA = 14,
            [Description("تودیع وثیقه")]
            CCPA = 15,
            [Description("هزینه عمومی و امور روزمره")]
            GPAC = 16,
            [Description("کمکهای نقدی و خیریه")]
            CPAC = 17,
            [Description("خرید کالا")]
            GPPC = 18,
            [Description("خرید خدمات")]
            SPAC = 19,
            [Description("مشمول نبودن طبق ضوابط ابلاغی")]
            NOTINCLUDEDCONFORMINGNOTIFIEDCRITERIA = 8765
        }
    }
}
