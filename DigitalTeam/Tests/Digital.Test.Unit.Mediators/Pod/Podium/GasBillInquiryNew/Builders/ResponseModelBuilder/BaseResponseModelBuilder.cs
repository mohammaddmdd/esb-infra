using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models;
using Mediator.Dgt.Pod.Podium.GasBillInquiry.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GasBillInquiryNew.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidResponseModel { get; private set; }

        public static ResponseInnerResult ValidResponseInnerResultModel { get; private set; }

        static BaseResponseModelBuilder()
        {
            ValidResponseInnerResultModel = BuildValidInnerResponseModel(BuildValidNigcBillWSResultModel());
            ValidResponseModel = BuildValidResponseModel(ValidResponseInnerResultModel);
        }

        public static Response BuildValidResponseModel(ResponseInnerResult result)
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                Result = new ResponseData
                {
                    Result = result.ToJson(),
                    StatusCode = RandomGenerator.IntegerMaker.Get()
                }
            };
        }

        public static ResponseInnerResult BuildValidInnerResponseModel(ReponseNigcBillWSResult result)
        {
            return new ResponseInnerResult()
            {
                Envelope = new ResponseEnvelope()
                {
                    Body = new ResponseBody()
                    {
                        NigcBillWSResponse = new ResponseNigcBillWSResponse()
                        {
                            NigcBillWSResult = result
                        }
                    }
                }
            };
        }

        private static ReponseNigcBillWSResult BuildValidNigcBillWSResultModel()
        {
            return new ReponseNigcBillWSResult()
            {
                Name = RandomGenerator.StringMaker.Get(),

                CityName = RandomGenerator.StringMaker.Get(),

                Unit = RandomGenerator.StringMaker.Get(),

                DomainCode = RandomGenerator.StringMaker.Get(),

                BuildingId = RandomGenerator.StringMaker.Get(),

                SerialNo = RandomGenerator.StringMaker.Get(),

                Capacity = RandomGenerator.StringMaker.Get(),

                Kind = RandomGenerator.StringMaker.Get(),

                PrevDate = RandomGenerator.StringMaker.Get(),

                CurrDate = RandomGenerator.StringMaker.Get(),

                PrevValue = RandomGenerator.StringMaker.Get(),

                CurrValue = RandomGenerator.StringMaker.Get(),

                StandardConsumption = RandomGenerator.StringMaker.Get(),

                GasPriceValue = RandomGenerator.StringMaker.Get(),

                AbonnmanValue = RandomGenerator.StringMaker.Get(),

                Tax = RandomGenerator.StringMaker.Get(),

                Assurance = RandomGenerator.StringMaker.Get(),

                MiscCostValue = RandomGenerator.StringMaker.Get(),

                NotMovingAmount = RandomGenerator.StringMaker.Get(),

                MovingAmount = RandomGenerator.StringMaker.Get(),

                NotPayedBills = RandomGenerator.StringMaker.Get(),

                SequenceNumber = RandomGenerator.StringMaker.Get(),

                PrevRounding = RandomGenerator.StringMaker.Get(),

                CurrRounding = RandomGenerator.StringMaker.Get(),

                VillageTax = RandomGenerator.StringMaker.Get(),

                PayAmount = RandomGenerator.StringMaker.Get(),

                PayTimeoutDate = RandomGenerator.StringMaker.Get(),

                BankPayId = RandomGenerator.StringMaker.Get(),

                BankBillId = RandomGenerator.StringMaker.Get(),

            };
        }

        private static ReponseNigcBillWSResult BuildNullNigcBillWSResultModel()
        {
            return new ReponseNigcBillWSResult()
            {
                Name = null,

                CityName = null,

                Unit = null,

                DomainCode = null,

                BuildingId = null,

                SerialNo = null,

                Capacity = null,

                Kind = null,

                PrevDate = null,

                CurrDate = null,

                PrevValue = null,

                CurrValue = null,

                StandardConsumption = null,

                GasPriceValue = null,

                AbonnmanValue = null,

                Tax = null,

                Assurance = null,

                MiscCostValue = null,

                NotMovingAmount = null,

                MovingAmount = null,

                NotPayedBills = null,

                SequenceNumber = null,

                PrevRounding = null,

                CurrRounding = null,

                VillageTax = null,

                PayAmount = null,

                PayTimeoutDate = null,

                BankPayId = null,

                BankBillId = null,

            };
        }

        public static Response BuildBaseNullValidModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = null,
                ReferenceNumber = null,
                ErrorCode = RandomGenerator.StringMaker.GetNumeric(2),
                Count = null,
                Ott = null,
                Result = new ResponseData
                {
                    Result = BuildValidInnerResponseModel(BuildNullNigcBillWSResultModel()).ToJson(),
                    StatusCode = 200
                }
            };
        }
    }
}
