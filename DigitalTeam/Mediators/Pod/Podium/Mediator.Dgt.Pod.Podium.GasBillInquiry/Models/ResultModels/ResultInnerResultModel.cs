using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResultModels
{
    public class ResultInnerResult
    {
        public string Name { get; set; }

        public string CityName { get; set; }

        public string Unit { get; set; }

        public string DomainCode { get; set; }

        public string BuildingId { get; set; }

        public string SerialNo { get; set; }

        public string Capacity { get; set; }

        public string Kind { get; set; }

        public string PreviouseDate { get; set; }

        public string CurrentDate { get; set; }

        public string PreviouseValue { get; set; }

        public string CurrentValue { get; set; }

        public string StandardConsumption { get; set; }

        public string GasPriceValue { get; set; }

        public string AbonnmanValue { get; set; }

        public string Tax { get; set; }

        public string Assurance { get; set; }

        public string MiscCostValue { get; set; }

        public string NotMovingAmount { get; set; }

        public string MovingAmount { get; set; }

        public string NotPayedBills { get; set; }

        public string SequenceNumber { get; set; }

        public string PreviouseRounding { get; set; }

        public string CurrentRounding { get; set; }

        public string VillageTax { get; set; }

        public string PayAmount { get; set; }

        public string PayTimeoutDate { get; set; }

        public string BankPayId { get; set; }

        public string BankBillId { get; set; }

        public static ResultInnerResult Create(ResponseInnerResult responseInnerResult)
        {
            if (responseInnerResult?.Envelope?.Body?.NigcBillWSResponse?.NigcBillWSResult == null)
                return null;

            var data = responseInnerResult?.Envelope?.Body?.NigcBillWSResponse?.NigcBillWSResult;
            return new ResultInnerResult()
            {
                AbonnmanValue = data.AbonnmanValue,
                Assurance = data.Assurance,
                BankBillId = data.BankBillId,
                BankPayId = data.BankPayId,
                BuildingId = data.BuildingId,
                Capacity = data.Capacity,
                CityName = data.CityName,
                CurrentDate = data.CurrDate,
                CurrentRounding = data.CurrRounding,
                CurrentValue = data.CurrValue,
                DomainCode = data.DomainCode,
                GasPriceValue = data.GasPriceValue,
                Kind = data.Kind,
                MiscCostValue = data.MiscCostValue,
                MovingAmount = data.MovingAmount,
                Name = data.Name,
                NotMovingAmount = data.NotMovingAmount,
                NotPayedBills = data.NotPayedBills,
                PayAmount = data.PayAmount,
                PayTimeoutDate = data.PayTimeoutDate,
                PreviouseDate = data.PrevDate,
                PreviouseRounding = data.PrevRounding,
                PreviouseValue = data.PrevValue,
                SequenceNumber = data.SequenceNumber,
                SerialNo = data.SerialNo,
                StandardConsumption = data.StandardConsumption,
                Tax = data.Tax,
                Unit = data.Unit,
                VillageTax = data.VillageTax
            };
        }
    }
}
