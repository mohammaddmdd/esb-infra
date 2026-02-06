using Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Extensions;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.TavanirBranchInfo.Models.ResultModels
{
    public class ResultBranchInfoData
    {
        public long? BillIdentifier { get; set; }

        public bool IsPaid { get; set; }

        public long? PaymentIdentifier { get; set; }

        public long? CompanyCode { get; set; }

        public string CompanyName { get; set; }

        public long? Phase { get; set; }

        public long? VoltageType { get; set; }

        public long? Amper { get; set; }

        public decimal? ContractDemand { get; set; }

        public long? TariffType { get; set; }

        public long? CustomerType { get; set; }

        public string CustomerName { get; set; }

        public string NationalCode { get; set; }

        public string CustomerFamily { get; set; }

        public string TelNumber { get; set; }

        public string MobileNumber { get; set; }

        public string ServiceAdd { get; set; }

        public string ServicePostCode { get; set; }

        public long? LocationStatus { get; set; }

        public string SerialNumber { get; set; }

        public string LicenseExpireDate { get; set; }

        public long? SubscriptionId { get; set; }

        public long? FileSerialNumber { get; set; }

        public decimal? XDegree { get; set; }

        public decimal? YDegree { get; set; }

        public long? PowerCount { get; set; }

        public long? BranchCode { get; set; }

        public long? BlackoutCity { get; set; }

        public string LastUpdateTime { get; set; }

        public long? PreviousEnergyDebit { get; set; }

        public decimal? Lat { get; set; }

        public decimal? Long { get; set; }

        public string City { get; set; }

        public string AnsweringPhone { get; set; }

        public string SubscriberBase { get; set; }

        public long? AdjustmentFactor { get; set; }

        public long? DigitNumber { get; set; }

        public string MeterModelForeignKey { get; set; }

        public long? CityForeignKey { get; set; }

        public string TariffForeignKey { get; set; }

        public long? NormalTime { get; set; }

        public long? PeakTime { get; set; }

        public long? LowTime { get; set; }

        public string PreviousReadingDate { get; set; }

        public string ReadingDate { get; set; }

        public long? GrossAmount { get; set; }

        public string PaymentDeadLine { get; set; }

        public string LastReadDate { get; set; }

        public static ResultBranchInfoData Create(ResponseBranchInfo data)
        {
            if (data == null)
                return null;

            return new ResultBranchInfoData()
            {
                Amper = data.Amper,
                CompanyCode = data.CompanyCode,
                CompanyName = data.CompanyName,
                ContractDemand = data.ContractDemand,
                CustomerName = data.CustomerName,
                CustomerType = data.CustomerType,
                FileSerialNumber = data.FileSerialNumber,
                IsPaid = data.IsPaid,
                LicenseExpireDate = data.LicenseExpireDate.HasValue ? data.LicenseExpireDate?.ToPersianDate() : null,
                LocationStatus = data.LocationStatus,
                MobileNumber = data.MobileNumber,
                Phase = data.Phase,
                SerialNumber = data.SerialNumber,
                ServiceAdd = data.ServiceAdd,
                ServicePostCode = data.ServicePostCode,
                SubscriptionId = data.SubscriptionId,
                TariffType = data.TariffType,
                TelNumber = data.TelNumber,
                VoltageType = data.VoltageType,
                XDegree = data.XDegree,
                YDegree = data.YDegree,
                AdjustmentFactor = data.AdjustmentFactor,
                AnsweringPhone = data.AnsweringPhone,
                BlackoutCity = data.BlackoutCity,
                BranchCode = data.BranchCode,
                City = data.city,
                CityForeignKey = data.CityFk,
                CustomerFamily = data.CustomerFamily,
                DigitNumber = data.DigitNumber,
                GrossAmount = data.GrossAmt,
                LastUpdateTime = data.LastUpdateTime.HasValue ? data.LastUpdateTime?.ToPersianDate() : null,
                Lat = data.Lat,
                Long = data.Long,
                LowTime = data.LowTime,
                MeterModelForeignKey = data.MeterModelFk,
                NationalCode = data.NationalCode,
                NormalTime = data.NormalTime,
                PeakTime = data.PeakTime,
                PreviousEnergyDebit = data.PreviousEnergyDebit,
                PreviousReadingDate = data.PrevReadingDate.HasValue ? data.PrevReadingDate?.ToPersianDate() : null,
                PowerCount = data.PwrCnt,
                ReadingDate = data.ReadingDate.HasValue ? Convert.ToDateTime(data.ReadingDate).ToPersianDate() : null,
                SubscriberBase = data.SubscriberBase,
                TariffForeignKey = data.TariffFk,
                BillIdentifier = data.BillIdentifier,
                LastReadDate = data.LastReadDate.HasValue ? data.LastReadDate?.ToPersianDate() : null,
                PaymentDeadLine = data.PaymentDeadLine.HasValue ? data.PaymentDeadLine?.ToPersianDate() : null,
                PaymentIdentifier = data.PaymentIdentifier
            };
        }

    }
}
