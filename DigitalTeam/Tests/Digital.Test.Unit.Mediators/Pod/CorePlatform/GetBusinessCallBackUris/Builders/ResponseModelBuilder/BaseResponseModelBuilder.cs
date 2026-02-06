using System;
using System.Collections.Generic;
using System.Text;
using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Digital.Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Ipg.GetRedirectUri.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidSuccessModel { get; }
        public static Response ValidFailedModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidSuccessModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidSuccessModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.IntegerMaker.Get(0, 0).ToString(),
                HasError = false,
                Message = string.Empty,
                MessageId = 0,
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
                Result = GetResponseCallBackUri()

            };
        }

        public static List<ResponseCallBackUri> GetResponseCallBackUri()
        {
            List<ResponseCallBackUri> items = new List<ResponseCallBackUri>();

            for (int i = 0; i < RandomGenerator.IntegerMaker.Get(1, 5); i++)
            {
                ResponseCallBackUri item = new ResponseCallBackUri()
                {
                    Active = RandomGenerator.BoolMaker.Get(),
                    Business = new ResponseBusiness()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        Phone = RandomGenerator.StringMaker.Get(),
                        SsoId = RandomGenerator.StringMaker.Get(),
                        Sheba = RandomGenerator.StringMaker.Get(),
                        ServiceCallName = RandomGenerator.StringMaker.Get(),

                        Image = RandomGenerator.StringMaker.Get(),
                        Rate = new ResponseRate()
                        {
                            MyRate = RandomGenerator.LongMaker.Get(),
                            RateCount = RandomGenerator.LongMaker.Get(),
                            Rate = RandomGenerator.LongMaker.Get()
                        },
                        ImageInfo = new ResponseImageInfo()
                        {
                            ActualHeight = RandomGenerator.LongMaker.Get(),
                            ActualWidth = RandomGenerator.LongMaker.Get(),
                            Id = RandomGenerator.LongMaker.Get(),
                            Height = RandomGenerator.LongMaker.Get(),
                            Width = RandomGenerator.LongMaker.Get(),
                            Description = RandomGenerator.StringMaker.Get(),
                            HashCode = RandomGenerator.StringMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),

                        },
                        NumOfProducts = RandomGenerator.LongMaker.Get(),
                    },
                    CreationDate = RandomGenerator.StringMaker.Get(),
                    Id = RandomGenerator.LongMaker.Get(),
                    Url = RandomGenerator.StringMaker.Get(),
                };
                items.Add(item);
            }
            return items;
        }
        private static Response BuildFailedModel()
        {
            return new Response()
            {
                Count = RandomGenerator.IntegerMaker.Get(),
                ErrorCode = RandomGenerator.IntegerMaker.Get(0, 0).ToString(),
                HasError = true,
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get(),
            };
        }
    }
}
