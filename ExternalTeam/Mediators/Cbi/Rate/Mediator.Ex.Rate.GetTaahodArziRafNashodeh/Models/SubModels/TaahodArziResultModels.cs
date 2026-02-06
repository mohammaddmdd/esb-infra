using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models.SubModels
{
    public class ResultData
    {
        public decimal? DarsadTaahodArziRafNashodeh { get; set; }
        public decimal? Mablagh { get; set; }
        public bool? Mojaz { get; set; }
        public string? ShenasehMelliOrShomarehKartBazargani { get; set; }

        public static ResultData Create(ReturnResult taahodArzi)
        {
            if (taahodArzi is null)
                return null;

            return new ResultData
            {
                DarsadTaahodArziRafNashodeh = taahodArzi.DarsadTaahodArziRafNashodeh.ToSafeDecimal(),
                Mablagh = taahodArzi.Mablagh.ToSafeDecimal(),
                Mojaz = taahodArzi.Mojaz.ToSafeBool(),
                ShenasehMelliOrShomarehKartBazargani = taahodArzi.ShenasehMelliorShomarehKartBazargani
            };
        }
    }

}
