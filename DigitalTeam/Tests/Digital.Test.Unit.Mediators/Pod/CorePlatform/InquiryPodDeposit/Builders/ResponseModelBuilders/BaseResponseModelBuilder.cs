using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.InquiryPodDeposit.Builders.ResponseModelBuilders
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public Response ValidModelNotFound { get; }

        public BaseResponseModelBuilder()
        {

            ValidModel = BuildValidModel();
            ValidModelNotFound = BuildValidModelNotFound();
        }

        private Response BuildValidModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new ResponseInquiryPodDeposit()
                {
                    AccountState = RandomGenerator.StringMaker.Get(),
                    Amount = RandomGenerator.DecimalMaker.Get(),
                    CardNumber = RandomGenerator.StringMaker.GetRandomPodCardNumber(),
                    CellphoneNumber = RandomGenerator.StringMaker.GetMobileNumber(),
                    CurrencyCode = RandomGenerator.StringMaker.Get(),
                    DepositNumber = RandomGenerator.StringMaker.Get(),
                    DepositType = RandomGenerator.LongMaker.Get(),
                    FirstName = RandomGenerator.StringMaker.Get(),
                    LastName = RandomGenerator.StringMaker.Get(),
                    NationalCode = RandomGenerator.StringMaker.Get(),
                    PasargadCustomerNumber = RandomGenerator.StringMaker.Get(),
                    Sheba = RandomGenerator.StringMaker.GetIban(),
                    UserId = RandomGenerator.LongMaker.Get(),
                    WithdrawableAmount = RandomGenerator.DecimalMaker.Get(),
                    Owners = new List<ResponseOwners> { new ResponseOwners() {
                        FirstName= RandomGenerator.StringMaker.Get(),
                        LastName= RandomGenerator.StringMaker.Get(),
                        NationalCode= RandomGenerator.StringMaker.Get(),
                        OwnerPercent= RandomGenerator.LongMaker.Get(),
                        PersonType= RandomGenerator.LongMaker.Get(),
                        State= RandomGenerator.StringMaker.Get(),
                        UserId=RandomGenerator.LongMaker.Get()
                        }
                    }
                }
            };
        }

        private static Response BuildValidModelNotFound()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                //Result = new List<ResponseBlockInfoSrv> { }
            };
        }

        protected static Response BuildBaseNullModel()
        {
            return new Response()
            {
                HasError = false,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(0),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new ResponseInquiryPodDeposit()
                {
                    AccountState = null,
                    Amount = null,
                    CardNumber = null,
                    CellphoneNumber = null,
                    CurrencyCode = null,
                    DepositNumber = null,
                    DepositType = null,
                    FirstName = null,
                    LastName = null,
                    NationalCode = null,
                    PasargadCustomerNumber = null,
                    Sheba = null,
                    UserId = null,
                    WithdrawableAmount = null,
                    Owners = new List<ResponseOwners>
                    {
                        new ResponseOwners()
                        {
                            FirstName = null,
                            LastName = null,
                            NationalCode = null,
                            OwnerPercent = null,
                            PersonType = null,
                            State = null,
                            UserId = null
                        }
                    }
                }
            };
        }
    }
}
