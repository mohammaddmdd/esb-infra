using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models;
using Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels;
using System;
using System.Collections.Generic;
using Xunit;

namespace Digital.Test.Unit.Mediators.PodDgt.Siagh.Builders.ResponseModelBuilders
{
    internal class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static Response ValidSuccessfulModel { get; }

        public static Response ValidFailedModel { get; }

        static ResponseModelBuilder()
        {
            ValidSuccessfulModel = BuildSuccessModel();
            ValidFailedModel = BuildFailedModel();
        }

        public static TheoryData<InputTest> FailedModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },ValidFailedModel.ToJson())
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> NullModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildBaseNullModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildNullObjectsModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildEmptyUnblockInfoSrvListModel().ToJson()),
                    InputTest.Set(new [] {  RsCodeResource.SuccessResult.ToSafeInt() }, BuildUnblockInfoSrvListEmptyUnblockInfoModel().ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = RandomGenerator.StringMaker.Get(2),
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get()
            };
        }

        private static Response BuildSuccessModel()
        {
            return new Response()
            {
                HasError = true,
                MessageId = 0,
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                ErrorCode = String.Empty,
                Count = 0,
                Ott = RandomGenerator.StringMaker.Get(20),
                Message = RandomGenerator.StringMaker.Get(),
                Result = new List<ResponseBlockInfoSrv>
                {
                    new ResponseBlockInfoSrv
                    {
                        Amount=RandomGenerator.LongMaker.Get(),
                        BlockEndDate=RandomGenerator.LongMaker.Get(),
                        BlockedUser=new ResponseBlockedUser()
                        {
                            Id=RandomGenerator.LongMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            ProfileImage=RandomGenerator.StringMaker.Get(),
                            SsoId=RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                        },
                        BranchCode=RandomGenerator.DecimalMaker.Get(),
                        CauseType=RandomGenerator.StringMaker.Get(),
                        CreationDate=RandomGenerator.LongMaker.Get(),
                        Currency= new ResponseCurrency()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get()
                        },
                        Description=RandomGenerator.StringMaker.Get(),
                        Id=RandomGenerator.LongMaker.Get(),
                        Issuer=new ReponseIssuer()
                        {
                            Id=RandomGenerator.LongMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get(),
                            ProfileImage=RandomGenerator.StringMaker.Get(),
                            SsoId=RandomGenerator.StringMaker.Get(),
                            SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                        },
                        LetterInfo= new ResponseLetterInfo()
                        {
                            Cause=RandomGenerator.StringMaker.Get(),
                            Description=RandomGenerator.StringMaker.Get(),
                            FileAddress=RandomGenerator.StringMaker.Get(),
                            Id=RandomGenerator.LongMaker.Get(),
                            LetterDate=RandomGenerator.LongMaker.Get(),
                            Organization=RandomGenerator.StringMaker.Get(),
                            Number=RandomGenerator.StringMaker.Get(),
                            ReceiptDate=RandomGenerator.LongMaker.Get(),
                            Title=RandomGenerator.StringMaker.Get()
                        },
                        SrcGuild=new ResponseSrcGuild()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Id=RandomGenerator.LongMaker.Get(),
                            ImageInfo=new ResponseImageInfo()
                            {
                                Id=RandomGenerator.LongMaker.Get(),
                                Name=RandomGenerator.StringMaker.Get(),
                                ActualHeight=RandomGenerator.LongMaker.Get(),
                                ActualWidth=RandomGenerator.LongMaker.Get(),
                                Description=RandomGenerator.StringMaker.Get(),
                                HashCode=RandomGenerator.StringMaker.Get(),
                                Height=RandomGenerator.LongMaker.Get(),
                                Width=RandomGenerator.LongMaker.Get(),
                            },
                            Name=RandomGenerator.StringMaker.Get(),
                            Selected=RandomGenerator.BoolMaker.Get(),
                        },
                        SrcWallet=RandomGenerator.StringMaker.Get(),
                        Status=RandomGenerator.StringMaker.Get(),
                        Type=RandomGenerator.StringMaker.Get(),
                        UnblockAmount=RandomGenerator.DecimalMaker.Get(),
                        UniqueId=RandomGenerator.StringMaker.Get(),
                        WillBeBlockAmount=RandomGenerator.DecimalMaker.Get(),
                        Wallet=new ResponseWallet()
                        {
                            Code=RandomGenerator.StringMaker.Get(),
                            Name=RandomGenerator.StringMaker.Get()
                        },
                        UnblockInfoSrvList= new List<ResponseUnblockInfo>
                        {
                            new ResponseUnblockInfo()
                            {

                                CreationDate=RandomGenerator.LongMaker.Get(),
                                Description=RandomGenerator.StringMaker.Get(),
                                Id=RandomGenerator.LongMaker.Get(),
                                Issuer=new ReponseIssuer()
                                {
                                    Id=RandomGenerator.LongMaker.Get(),
                                    Name=RandomGenerator.StringMaker.Get(),
                                    ProfileImage=RandomGenerator.StringMaker.Get(),
                                    SsoId=RandomGenerator.StringMaker.Get(),
                                    SsoIssuerCode=RandomGenerator.LongMaker.Get(),
                                },
                                UnblockInfoLetterSrv=new ResponseUnblockInfoLetterSrv()
                                {
                                    Cause=RandomGenerator.StringMaker.Get(),
                                    Description=RandomGenerator.StringMaker.Get(),
                                    FileAddress=RandomGenerator.StringMaker.Get(),
                                    Id=RandomGenerator.LongMaker.Get(),
                                    LetterDate=RandomGenerator.LongMaker.Get(),
                                    Organization=RandomGenerator.StringMaker.Get(),
                                    Number=RandomGenerator.StringMaker.Get(),
                                    ReceiptDate=RandomGenerator.LongMaker.Get(),
                                    Title=RandomGenerator.StringMaker.Get(),
                                },
                            }
                        }
                    }
                }
            };
        }

        private static Response BuildNullObjectsModel()
        {
            var model = BuildBaseNullModel();
            model.Result = new List<ResponseBlockInfoSrv>
            {
                new ResponseBlockInfoSrv
                {
                    BlockedUser = null,
                    Currency = null,
                    Issuer = null,
                    LetterInfo = null,
                    SrcGuild = null,
                    Wallet = null,
                    UnblockInfoSrvList = null
                }
            };

            return model;
        }

        private static Response BuildEmptyUnblockInfoSrvListModel()
        {
            var model = BuildBaseNullModel();
            model.Result = new List<ResponseBlockInfoSrv>() { new ResponseBlockInfoSrv() { UnblockInfoSrvList = new List<ResponseUnblockInfo>() } };
            return model;
        }

        private static Response BuildUnblockInfoSrvListEmptyUnblockInfoModel()
        {
            var model = BuildBaseNullModel();
            model.Result = new List<ResponseBlockInfoSrv>() { new ResponseBlockInfoSrv() { UnblockInfoSrvList = new List<ResponseUnblockInfo>() { new ResponseUnblockInfo() } } };
            return model;
        }
    }
}
