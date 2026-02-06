using Mediator.In.ModernBanking.SendTransferOtp.Models;
using Xunit;
using System.Collections.Generic;

namespace MediatorTests.Public.ModernBanking.SendTransferOtp
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptySourceDepositNumber(),
                   AddNonNumericTransactionType(),
                   AddEmptyAmount(),
                   AddNonNumericAmount(),
                   AddEmptyDestDepositNumber(),
                  AddEmptyTransferData()
                };
                return data;
            }
        }

        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
                };
                return data;
            }
        }

        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "1",
                TransferData = new  List<TransferData> { new TransferData() {Amount = "1000", DestDepositNumber = "323.40.10520.1" } }
                 
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel();
        }

        private static RequestModel AddEmptySourceDepositNumber()
        {
            return new RequestModel
            {
                SourceDepositNumber = "",
                TransactionType = "1",
                TransferData = new List<TransferData> { new TransferData() { Amount = "1000", DestDepositNumber = "323.40.10520.1" } }
            };
        }

        private static RequestModel AddNonNumericTransactionType()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "a",
                TransferData = new List<TransferData> { new TransferData() { Amount = "1000", DestDepositNumber = "323.40.10520.1" } }
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "1",
                TransferData = new List<TransferData> { new TransferData() { Amount = "", DestDepositNumber = "323.40.10520.1" } }
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "1",
                TransferData = new List<TransferData> { new TransferData() { Amount = "a", DestDepositNumber = "323.40.10520.1" } }
            };
        }

        private static RequestModel AddEmptyDestDepositNumber()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "1",
                TransferData = new List<TransferData> { new TransferData() { Amount = "1000", DestDepositNumber = "" } }
            };
        }

        private static RequestModel AddEmptyTransferData()
        {
            return new RequestModel
            {
                SourceDepositNumber = "323.40.10520.1",
                TransactionType = "1",
                TransferData = null
            };
        }


    }
}
