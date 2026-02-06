using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models;
using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.PodSpace.SearchDocument.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response ValidBaseNullModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidBaseNullModel = BuildBaseNullModel();
        }

        public static TheoryData<InputTest> InvalidResponseValue
        {
            get
            {
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, null),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, string.Empty),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, "  "),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() }, "{'title':'test'}")
                };

                return theoryData;
            }
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                Path = RandomGenerator.StringMaker.Get(),
                Reference = RandomGenerator.StringMaker.Get(),
                Timestamp = RandomGenerator.StringMaker.Get(),
                Status = (int)HttpStatusCode.OK,
                Result = new ResponseData()
                {
                    Count = RandomGenerator.IntegerMaker.Get(1, 1),
                    List = new List<ResponseList>()
                    {
                        new ResponseList()
                        {
                            Status = RandomGenerator.StringMaker.Get(),
                            Attachments = RandomGenerator.ListMaker.GetString(1),
                            BranchId = RandomGenerator.LongMaker.Get(),
                            Created = RandomGenerator.LongMaker.Get(),
                            Updated = RandomGenerator.LongMaker.Get(),
                            FileHash = RandomGenerator.StringMaker.Get(),
                            FormType = RandomGenerator.StringMaker.Get(),
                            Name = RandomGenerator.StringMaker.Get(),
                            TrackId = RandomGenerator.StringMaker.Get(),
                            Details = new ResponseDetails()
                            {
                                QrCode = RandomGenerator.StringMaker.Get()
                            },
                            Uploader = new ResponseUploader()
                            {
                                Name = RandomGenerator.StringMaker.Get(),
                                Avatar = RandomGenerator.StringMaker.Get(),
                                Username = RandomGenerator.StringMaker.Get(),
                                SsoId = RandomGenerator.LongMaker.Get(),
                                Roles = RandomGenerator.ListMaker.GetString(1),
                                PersonalNumber = RandomGenerator.LongMaker.Get()
                            },
                            Papers = new List<ResponsePapers>()
                            {
                                new ResponsePapers()
                                {
                                    FileHash = RandomGenerator.StringMaker.Get(),
                                    Status = RandomGenerator.StringMaker.Get(),
                                }
                            }
                        }
                    }
                }
            };
        }

        private static Response BuildBaseNullModel()
        {
            return new Response()
            {
                Path = RandomGenerator.StringMaker.Get(),
                Reference = RandomGenerator.StringMaker.Get(),
                Timestamp = RandomGenerator.StringMaker.Get(),
                Status = (int)HttpStatusCode.OK,
                Error = null,
                Message = null,
                Result = new ResponseData()
                {
                    Count = null,
                    List = new List<ResponseList>()
                    {
                        new ResponseList()
                        {
                            Status = null,
                            Attachments = new List<string> { null },
                            BranchId = null,
                            Created = null,
                            Updated = null,
                            FileHash = null,
                            FormType = null,
                            Name = null,
                            TrackId = null,
                            Details = new ResponseDetails()
                            {
                                QrCode = null
                            },
                            Uploader = new ResponseUploader()
                            {
                                Name = null,
                                Avatar = null,
                                Username = null,
                                SsoId = null,
                                PersonalNumber = null,
                                Roles = new List<string> { null }
                            },
                            Papers = new List<ResponsePapers>()
                            {
                                new ResponsePapers()
                                {
                                    FileHash =null,
                                    Status = null,
                                }
                            }
                        }
                    }
                }
            };
        }
    }
}