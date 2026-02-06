using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels
{
    public class ResultData
    {
        [Description("ﺗﺎرﯾﺦ ﺳﻨﺪ ﺷﻤﺴﯽ")]
        public string UserSellDateTimeShamsi { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺳﻨﺪ ﻣﯿﻼدي")]
        public string UserSellDateTimeMiladi { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺛﺒﺖ ﺷﻤﺴﯽ")]
        public string CreateDateTimeShamsi { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺛﺒﺖ ﻣﯿﻼدي")]
        public string CreateDateTimeMiladi { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺗﺎﯾﯿﺪ/ﻋﺪم ﺗﺎﯾﯿﺪ  شمسی")]
        public string AcceptOrRejectDateTimeShamsi { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺗﺎﯾﯿﺪ/ﻋﺪم ﺗﺎﯾﯿﺪ میلادی")]
        public string AcceptOrRejectDateTimeMiladi { get; set; }

        [Description("وﺿﻌﯿﺖ ﺳﻨﺪ")]
        public string SellStatusId { get; set; }

        [Description("ﻧﻮع ﺳﻨﺪ")]
        public string SellType { get; set; }

        [Description("کد / شناسه ملی فروشنده")]
        public string SellerIdentity { get; set; }

        [Description("نام شخص / شرکت فروشنده")]
        public string SellerName { get; set; }

        [Description("کد /شناسه ملی خریدار")]
        public string BuyerIdentity { get; set; }

        [Description("ﻧﺎم ﺷﺨﺺ / ﺷﺮﮐﺖ ")]
        public string BuyerName { get; set; }

        [Description("ﮐﺪﭘﺴﺘﯽ ﻣﺒﺪا")]
        public string SourcePostalCode { get; set; }

        [Description("اﯾﺪي اﻧﺒﺎر ﻣﺒﺪا")]
        public string SourceWarehouseId { get; set; }

        [Description("ﮐﺪﭘﺴﺘﯽ ﻣﻘﺼﺪ")]
        public string DestPostalCode { get; set; }

        [Description("اﯾﺪي اﻧﺒﺎر ﻣﻘﺼﺪ")]
        public string DestWarehouseId { get; set; }

        [Description("ﺷﺮح ﺳﻨﺪ")]
        public string Description { get; set; }

        [Description("شناسه فروش")]
        public string SellTRDId { get; set; }

        [Description("شناسه")]
        public string Id { get; set; }

        [Description("کد بانک فروشنده")]
        public string SellerBankID { get; set; }

        [Description("نام بانک فروشنده")]
        public string SellerBankName { get; set; }

        [Description("شماره شبای فروشنده")]
        public string SellerIbanNumber { get; set; }

        [Description("اﻃﻼﻋﺎت ﺑﺎرﻧﺎﻣﻪ")]
        public BarnamehInformationResult BarnamehInformation { get; set; }

        [Description("جزئیات کالای تجاری خریداری شده")]
        public List<SellStuffBusinessDetailResult> SellStuffBusinessDetails { get; set; }


        public static ResultData Set(GetSellDetailsBusinessResponse response, string oldDateFormat, string newDateFormat, ILogger logger)
        {
            if (response == null) return null;

            return new ResultData
            {
                UserSellDateTimeShamsi = response.UserSellDateTime_Shamsi,
                UserSellDateTimeMiladi = response.UserSellDateTime_Miladi.ToDateTimeWithFormat(oldDateFormat, newDateFormat, logger),
                CreateDateTimeShamsi = response.CreateDateTime_Shamsi,
                CreateDateTimeMiladi = response.CreateDateTime_Miladi.ToDateTimeWithFormat(oldDateFormat, newDateFormat, logger),
                AcceptOrRejectDateTimeShamsi = response.AcceptOrRejectDateTime_Shamsi,
                AcceptOrRejectDateTimeMiladi = response.AcceptOrRejectDateTime_Miladi.ToDateTimeWithFormat(oldDateFormat, newDateFormat, logger),
                SellStatusId = response.SellStatusId,
                SellType = response.SellType,
                SellerBankID = response.SellerBankID,
                SellerBankName = response.SellerBankName,
                SellerIbanNumber = response.SellerIBANNumber,
                SellerIdentity = response.SellerIdentity,
                SellerName = response.SellerName,
                BuyerIdentity = response.BuyerIdentity,
                BuyerName = response.BuyerName,
                SourcePostalCode = response.SourcePostalCode,
                SourceWarehouseId = response.SourceWarehouseId,
                DestPostalCode = response.DestPostalCode,
                DestWarehouseId = response.DestWarehouseId,
                Description = response.Description,
                SellTRDId = response.SellTRDId,
                Id = response.Id,
                BarnamehInformation = BarnamehInformationResult.Set(response.BarnamehInformation),
                SellStuffBusinessDetails = response.SellStuffBusinessDetailsmodels?.SellStuffBusinessDetailsResponse?.Select(SellStuffBusinessDetailResult.Set).ToList()
            };
        }
    }
}
