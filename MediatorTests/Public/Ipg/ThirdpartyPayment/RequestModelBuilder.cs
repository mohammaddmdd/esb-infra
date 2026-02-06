using Mediator.IPG.ThidPartyPayment.Models;
using System;
using System.Collections.Generic;
using Mediator.IPG.ThidPartyPayment.Models;

namespace MediatorTests.Public.Ipg.ThirdpartyPayment
{
    internal class RequestModelBuilder
    {
        int merchantCode;
        private int terminalCode;
        private string cardNumber;
        private string pin2;
        private string cvv2;
        private int? expireMonth;
        private int? expireYear;
        private decimal amount;
        private int company;
        private string email;
        private string clientIP;
        private ModernTerminal terminal;
        private string transactionId;
        private string transactionDate;
        private string appName;
        private string cardHolderMobileNo;

        private readonly Random random = new Random(1);

        internal IEnumerable<object[]> GetValidInputs()
        {
            return GenerateList(() => BuildValidRequestModel());
        }

        internal IEnumerable<object[]> GetValidInputsForMobileAndTelephone()
        {
            return GenerateList(() => BuildValidRequestModelForMobileAndTelephoneTerminals());
        }

        internal IEnumerable<object[]> GetInvalidInputs()
        {
            return GenerateList(() => BuildInvalidRequestModel());
        }

        private IEnumerable<object[]> GenerateList(Func<InputRequest> func)
        {
            var list = new List<object[]>();
            for (int i = 0; i < Faker.RandomNumber.Next(5, 10); i++)
                list.Add(new object[] { func.Invoke() });

            return list;
        }

        private InputRequest BuildInvalidRequestModel()
        {
            SetSomeInValidValues();
            return Build();
        }

        private InputRequest BuildValidRequestModel()
        {
            SetSomeValidValues();
            return Build();
        }

        private InputRequest BuildValidRequestModelForMobileAndTelephoneTerminals()
        {
            SetSomeValidValuesForMobileAndTelephoneTerminals();
            return Build();
        }

        private void SetSomeValidValuesForMobileAndTelephoneTerminals()
        {
            cvv2 = null;
            expireMonth = null;
            expireYear = null;
            terminal = (ModernTerminal)random.Next(3, 5);

            SetDefaultValuesForAllTerminalTypes();
        }

        private void SetDefaultValuesForAllTerminalTypes()
        {
            merchantCode = Faker.RandomNumber.Next(1, 999);
            terminalCode = Faker.RandomNumber.Next(1, 999);
            cardNumber = "5022291022815599";
            pin2 = Faker.RandomNumber.Next(10000, 99999).ToString();
            amount = Faker.RandomNumber.Next(1, 99999999);
            company = Faker.RandomNumber.Next(1, 999);
            email = Faker.Internet.Email();
            clientIP = "10.100.10.10";
            transactionId = "C5163-E745de5282e164df59b9b4989bd244ea0-2554";
            transactionDate = "2020/10/11 13:21:20";
            appName = $"AppName{random.Next(1, 20)}";
            cardHolderMobileNo = $"091{random.Next(10000000, 99999999)}";
        }

        private void SetSomeValidValues()
        {
            cvv2 = Faker.RandomNumber.Next(100, 999).ToString();
            expireMonth = Faker.RandomNumber.Next(1, 12);
            expireYear = Faker.RandomNumber.Next(0, 99);
            terminal = (ModernTerminal)random.Next(5, 28);

            SetDefaultValuesForAllTerminalTypes();
        }

        private void SetSomeInValidValues()
        {
            cvv2 = string.Empty;
            expireMonth = random.Next(13, 25);
            expireYear = random.Next(-8, 1);
            terminal = (ModernTerminal)random.Next(0, 28);
            merchantCode = default;
            terminalCode = default;
            cardNumber = "5022291022815599";
            pin2 = random.Next(10000, 99999).ToString(); ;
            amount = default;
            company = default;
            email = string.Empty;
            clientIP = string.Empty;
            transactionId = random.Next(1, 999).ToString();
            transactionDate = string.Empty;
            appName = string.Empty;
            cardHolderMobileNo = string.Empty;

        }

        private InputRequest Build()
        {
            return new InputRequest
            {
                Amount = this.amount,
                CardNumber = this.cardNumber,
                AppName = this.appName,
                CardHolderMobileNo = this.cardHolderMobileNo,
                ClientIP = this.clientIP,
                Company = this.company,
                Cvv2 = this.cvv2,
                Email = this.email,
                ExpireMonth = this.expireMonth,
                ExpireYear = this.expireYear,
                MerchantCode = this.merchantCode,
                Pin2 = this.pin2,
                Terminal = this.terminal,
                TerminalCode = this.terminalCode,
                TransactionDate = this.transactionDate,
                TransactionId = this.transactionId
            };
        }

    }
}

