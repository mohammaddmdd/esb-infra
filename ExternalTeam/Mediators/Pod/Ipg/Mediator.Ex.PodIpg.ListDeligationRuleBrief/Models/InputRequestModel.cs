using System;
using System.Linq;
using Newtonsoft.Json;
using System.Globalization;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Helpers;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models
{
    public class InputRequest
    {
        [Description("شناسه تفویض")]
        public long? Id { get; set; }

        [Description("شناسه تفویض کننده")]
        public long? DelegatorId { get; set; }

        [Description("کد صنف تفویض")]
        public string GuildCode { get; set; }

        [Description("کد حساب دیجیتال")]
        public string Wallet { get; set; }

        [Description("کد دوره زمانی جهت بازنشانی")]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(NO_PERIOD,DAY_PERIOD,MONTH_PERIOD,WEEK_PERIOD,YEAR_PERIOD)=>1194")]
        public string PeriodCode { get; set; }

        [Description("ابتدای بازه تاریخ و زمان شروع تفویض شمسی")]
        public string FromStartDate { get; set; }

        [Description("انتهای بازه تاریخ و زمان شروع تفویض شمسی")]
        public string ToStartDate { get; set; }

        [Description("ابتدای بازه تاریخ و زمان اتمام شمسی")]
        public string FromExpireDate { get; set; }

        [Description("انتها بازه تاریخ و زمان اتمام شمسی")]
        public string ToExpireDate { get; set; }

        [Description("مبلغ از")]
        public string FromAmount { get; set; }

        [Description("مبلغ تا")]
        public string ToAmount { get; set; }

        [Description("توضیحات")]
        public string Description { get; set; }

        [Description("شناسه کاربر")]
        public string UserId { get; set; }

        [Description("لیست کد صنف های مجاز جهت استفاده")]
        public string[] PermittedGuildCode { get; set; }

        [Description("شناسه کسب و کارهای مجاز جهت استفاده")]
        public string[] PermittedBusinessId { get; set; }

        [Description("لیست شناسه محصولات مجاز جهت استفاده")]
        public string[] PermittedProductId { get; set; }

        [Description("کد ارز")]
        public string CurrencyCode { get; set; }

        [Description("رکورد شروع برای نمایش")]
        public long? Offset { get; set; }

        [Description("تعداد رکورد نمایش از محل آفست")]
        public long? Size { get; set; }

        [Description("نام کاربر")]
        public string FirstName { get; set; }

        [Description("نام خانوادگی کاربر")]
        public string LastName { get; set; }

        [Description("کد ملی کاربر")]
        public string NationalCode { get; set; }

        [Description("هش")]
        public string Hash { get; set; }

        [Description("فعال/غیرفعال")]
        public string Active { get; set; }

        [Description("ترتیب")]
        public string[] Order { get; set; }

        [Description("نام کاربری")]
        public string UserName { get; set; }

        [Description("شماره تلفن")]
        public string CellphoneNumber { get; set; }

        [Description("ایمیل")]
        public string Email { get; set; }

        [Description("پیش فرض")]
        public string Default { get; set; }

        [Description("شناسه مسدودی")]
        public string CreditBlockId { get; set; }

        [Description("شناسه یکتا")]
        public string UniqueId { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!string.IsNullOrEmpty(FromStartDate) && !PersianDateTimeHelper.TryParse(FromStartDate, out _))
                errorList.Add(CommonHelper.GenerateError(1207, "FromStartDate", FromStartDate));

            if (!string.IsNullOrEmpty(ToStartDate) && !PersianDateTimeHelper.TryParse(ToStartDate, out _))
                errorList.Add(CommonHelper.GenerateError(1207, "ToStartDate", ToStartDate));

            if (!string.IsNullOrEmpty(FromExpireDate) && !PersianDateTimeHelper.TryParse(FromExpireDate, out _))
                errorList.Add(CommonHelper.GenerateError(1207, "FromExpireDate", FromExpireDate));

            if (!string.IsNullOrEmpty(ToExpireDate) && !PersianDateTimeHelper.TryParse(ToExpireDate, out _))
                errorList.Add(CommonHelper.GenerateError(1207, "ToExpireDate", ToExpireDate));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }


        #region This is My Helper Called "DateTimeHelper" 

        //internal void ValidateRequest()
        //{
        //    var errorList = new List<ErrorItemWithValue>();

        //    if (!string.IsNullOrEmpty(FromStartDate) && !DateTimeHelper.TryParse(FromStartDate, out _))
        //        errorList.Add(CommonHelper.GenerateError(1207, "FromStartDate", FromStartDate));

        //    if (!string.IsNullOrEmpty(ToStartDate) && !DateTimeHelper.TryParse(ToStartDate, out _))
        //        errorList.Add(CommonHelper.GenerateError(1207, "ToStartDate", ToStartDate));

        //    if (!string.IsNullOrEmpty(FromExpireDate) && !DateTimeHelper.TryParse(FromExpireDate, out _))
        //        errorList.Add(CommonHelper.GenerateError(1207, "FromExpireDate", FromExpireDate));

        //    if (!string.IsNullOrEmpty(ToExpireDate) && !DateTimeHelper.TryParse(ToExpireDate, out _))
        //        errorList.Add(CommonHelper.GenerateError(1207, "ToExpireDate", ToExpireDate));

        //    if (errorList.Any())
        //        throw new MediatorException("InvalidRequest", 1038, errorList);
        //}

        #endregion
    }
}
