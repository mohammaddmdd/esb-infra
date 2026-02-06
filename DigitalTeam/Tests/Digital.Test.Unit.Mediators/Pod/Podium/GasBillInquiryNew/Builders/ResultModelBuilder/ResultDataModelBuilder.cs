using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResultModels;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Shared;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.ResultModelBuilder
{
    public class ResultDataModelBuilder
    {
        public Result CreateSuccessfull(Response response, ResponseInnerResult responseInnerResult)
        {
            return new Result
            {
                IsSuccess = true,
                RsCode = (int)RsCodeTypes.SuccessResult,
                ErrorList = null,
                Message = RandomGenerator.StringMaker.GetNumeric(5),
                ResultData = CreateResultInnerResult(response, responseInnerResult?.Envelope?.Body?.NigcBillWSResponse?.NigcBillWSResult)
            };
        }

        private ResultData CreateResultInnerResult(Response response, ReponseNigcBillWSResult data)
        {
            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott,
                Result = data == null ? null : new ResultInnerResult()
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
                }
            };
        }
    }
}
