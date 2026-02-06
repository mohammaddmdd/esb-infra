using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.TransferPaya.Start.Helpers
{
    public class CommonHelper
    {
        public static string GetCompleteSettlementDetailType(string detailType)
        {
            if (string.IsNullOrEmpty(detailType))
                return string.Empty; 
            
            return Enum.Parse(typeof(DetailTypeEnum),detailType) switch
            {
                DetailTypeEnum.POSA => "DETAIL_TYPE_DEPOSIT_SALARY",
                DetailTypeEnum.IOSP => "DETAIL_TYPE_INSURANCE_SERVICE_AFFAIR",
                DetailTypeEnum.HIPA => "DETAIL_TYPE_HEALTH_AFFAIR",
                DetailTypeEnum.ISAP => "DETAIL_TYPE_STOCK_INVESTMENT_AFFAIR",
                DetailTypeEnum.FXAP => "DETAIL_TYPE_CURRENCY_AFFAIRS",
                DetailTypeEnum.DRPA => "DETAIL_TYPE_BILL_DEBT_PAYMENT",
                DetailTypeEnum.RTAP => "DETAIL_TYPE_PENSION_AFFAIRS",
                DetailTypeEnum.MPTP => "DETAIL_TYPE_MOVABLE_PROPERTY_TRANSACTIONS",
                DetailTypeEnum.IMPT => "DETAIL_TYPE_REAL_ESTATE_TRANSACTIONS",
                DetailTypeEnum.LMAP => "DETAIL_TYPE_MANAGE_LIQUIDITY",
                DetailTypeEnum.CDAP => "DETAIL_TYPE_CUSTOMS_DUTIES",
                DetailTypeEnum.TCAP => "DETAIL_TYPE_TAX_SETTLEMENT",
                DetailTypeEnum.GEAC => "DETAIL_TYPE_OTHER_GOVERNMENT_SERVICES",
                DetailTypeEnum.LRPA => "DETAIL_TYPE_LOAN_REPAYMENT",
                DetailTypeEnum.CCPA => "DETAIL_TYPE_DEPOSIT_OF_ASSURANCE",
                DetailTypeEnum.GPAC => "DETAIL_TYPE_GENERAL_COST",
                DetailTypeEnum.CPAC => "DETAIL_TYPE_CHARITABLE_DONATIONS",
                DetailTypeEnum.GPPC => "DETAIL_TYPE_BUY_COMMODITY",
                DetailTypeEnum.SPAC => "DETAIL_TYPE_BUY_SERVICES",
                _ => "",
            };
        }
    }
}
