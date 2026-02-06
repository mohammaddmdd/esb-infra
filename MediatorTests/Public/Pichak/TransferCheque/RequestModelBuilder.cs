using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Pichak.TransferCheque.Start;
using MediatorTests.Shared;
using System.Collections.Generic;
using System;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;

namespace MediatorTests.Public.Pichak.TransferCheque
{
    internal class RequestModelBuilder
    {
        public RequestModel BuildValidModel()
        {
            return new RequestModel
            {
                AcceptTransfer = Convert.ToInt32(Faker.Boolean.Random()),
                BankCode = GetRandomBankCodeFromAppSetting(),
                Description = Faker.Lorem.Sentence(),
                Holder = ValidTestData.CustomerId,
                SayadId = ValidTestData.SayadId,
                Receivers = new List<Receiver> { new Receiver
                {
                    IdCode =ValidTestData.NationalCode,
                    IdType = "1",
                    Name =  string.Concat(Faker.Lorem.Words(2)),
                }},
                Signers = new List<Signers> { new Signers
                {
                    LegalStamp = Convert.ToInt32(Faker.Boolean.Random()),
                    Signer = new Signer
                    {
                         IdCode = ValidTestData.NationalCode,
                         IdType = "1",
                         Name = string.Concat(Faker.Lorem.Words(2)),
                         ShahabId = "1000002593440145"
                    }
                }}
            };
        }

        public RequestModel BuildInvalidModel()
        {
            return new RequestModel
            {
                AcceptTransfer = Faker.RandomNumber.Next(5, 7),
                BankCode = Faker.RandomNumber.Next(1, 1000).ToString(),
                Description = Faker.Lorem.Sentence(100),
                Holder = "000",
                SayadId = "1000000000000000",
                Receivers = new List<Receiver> { new Receiver
                {
                    IdCode ="1234",
                    IdType =Faker.RandomNumber.Next(1,4).ToString(),
                    Name =  Faker.Lorem.Sentence(100),
                }},
                Signers = new List<Signers> { new Signers
                {
                    LegalStamp = Convert.ToInt32(Faker.Boolean.Random()),
                    Signer = new Signer
                    {
                         IdCode ="1234",
                         IdType =Faker.RandomNumber.Next(1,4).ToString(),
                         Name =  Faker.Lorem.Sentence(100),
                         ShahabId = "100000259344014533"
                    }
                }}
            };
        }

        public byte[] BuildValidModelAsJsonAndInBytesFormat()
        {
            return Encoding.UTF8.GetBytes(BuildValidModel().ToJson());
        }

        private string GetRandomBankCodeFromAppSetting()
        {
            var bankCodeList = SystemSettings.RequestManagerOptions.MediatorOptions["EsbBankCodeMappings"]
                            .SplitString(",")
                            .Select(map => map.SplitString(":"))
                            .Select(d => d[0].ToLower()).ToList();
            var maxCount = Faker.RandomNumber.Next(0, bankCodeList.Count - 1);
            return bankCodeList[maxCount];


        }
    }
}
