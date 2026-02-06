using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NJsonSchema.Annotations;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.QueueProvider.Interfaces;
using System.ComponentModel;
using System.Net.NetworkInformation;
using TestKafka.Controllers;
using TestKafka.Models.DataCapture;

namespace TestKafka.Controllers
{

    public class StmtModel
    {
        public string FileName { get; set; }
        public string MessageIdentification { get; set; }
        public string CreationDateTime { get; set; }
        public string PageNumber { get; set; }
        public string LastPageIndicator { get; set; }
        public string AdditionalInformation { get; set; }
        public string Identification { get; set; }
        public string StatementCreationDateTime { get; set; }
        public string AccountProprietaryIdentification { get; set; }
        public string BalanceAmount { get; set; }
        public string BalanceCreditDebitIndicator { get; set; }
        public string BalanceDateTime { get; set; }
        public int TotalCount { get; set; }
        public List<StmtRecord> StmtRecords { get; set; }


        public static StmtModel Create()
        {
            Random rnd = new Random();
            int num = rnd.Next(1, 10);
            DateTime date = DateTime.Now;

            return new StmtModel
            {
                FileName = $"FileName_{num}",
                MessageIdentification = $"MessageIdentification_{num}",
                CreationDateTime = date.ToString(),
                PageNumber = $"PageNumber_{num}",
                LastPageIndicator = $"LastPageIndicator_{num}",
                AdditionalInformation = $"AdditionalInformation_{num}",
                Identification = $"Identification_{num}",
                StatementCreationDateTime = $"StatementCreationDateTime_{num}",
                AccountProprietaryIdentification = $"AccountProprietaryIdentification_{num}",
                BalanceAmount = $"BalanceAmount_{num}",
                BalanceCreditDebitIndicator = $"BalanceCreditDebitIndicator_{num}",
                BalanceDateTime = $"BalanceDateTime_{date}",
                TotalCount = num
            };
        }
    }


}

public class StmtRecord
{
    public string Amount { get; set; }
    public string CreditDebitIndicator { get; set; }
    public string ReversalIndicator { get; set; }
    public string ValueDateTime { get; set; }
    public string BankTransactionCode { get; set; }
    public string ChargesAmount { get; set; }
    public string ChargesProprietaryCode { get; set; }
    public string ChargesBearer { get; set; }
    public string MessageIdentification { get; set; }
    public string DebtorBIC { get; set; }
    public string CreditorBIC { get; set; }
    public string FileName { get; set; }
    public DateTime InsertDate { get; set; }


    public static StmtRecord Create()
    {
        Random rnd = new Random();
        int num = rnd.Next(1, 10);
        DateTime date = DateTime.Now;

        return new StmtRecord
        {
            FileName = $"FileName_{num}",
            Amount = (1000 + num).ToString(),
            BankTransactionCode = $"BankTransactionCode_{num}",
            ChargesAmount = $"ChargesAmount_{num}",
            ChargesBearer = $"ChargesBearer_{num}",
            ChargesProprietaryCode = $"ChargesProprietaryCode_{num}",
            CreditDebitIndicator = $"CreditDebitIndicator_{num}",
            CreditorBIC = $"CreditorBIC_{num}",
            DebtorBIC = $"DebtorBIC_{num}",
            MessageIdentification = $"MessageIdentification_{num}",
            ReversalIndicator = $"ReversalIndicator_{num}",
            ValueDateTime = date.ToString(),
            InsertDate = date.AddDays(-1)
        };
    }
}

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{


    private static readonly string[] Summaries = new[]
    {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly IEventBusHandler<string> _eventHandler;
    private readonly IEventBusHandler<ChildMessage> _eventHandlerT;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, IEventBusHandler<string> eventHandler, IEventBusHandler<ChildMessage> eventHandlerT)
    {
        _logger = logger;
        _eventHandler = eventHandler;
        _eventHandlerT = eventHandlerT;

    }
    public static ChildMessage GetPayaFee(int test, string iban, string deposit)
    {
        var payafee = new ChildMessage
        {
            ProducerCode = "esb",
            ResponseTopic = "",
            Version = 2,
            EventUid = Guid.NewGuid().ToString(),
            Tags = new[] { "tag1", "tag2" },
            DateTime = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds(),
            Shaba = iban,
            Amount = 5000000,
            FeeAmount = 132000,
            Deposit = deposit,
            DueDate = "14021213-164230",
            TraceNumber = "234",
            Uid = Guid.NewGuid().ToString()

        };
        var payafeeString = $@"{{""producerCode"":""Response Topic Producer"",""responseTopic"":null,""eventUid"":""961842a6-2626-468d-93d9-1d9332ab97c8"",""tags"":[""t1"",""t2""],""dateTime"":1709557950620,""version"":1,""shaba"":""IR760570000101000000100098"",""amount"":123,""feeAmount"":123,""deposit"":""789"",""uid"":""d83ead79-0317-4e17-9a50-b82d88baa046"",""traceNumber"":""3"",""dueDate"":""14021214-164230""}}";
        return payafee;
    }


    public string FileName { get; set; } = string.Empty;
    public int TotalCount { get; set; }

    [HttpGet]
    public async Task<QueueConversionMessage> Get(int totalCount, int type, string transId, string fileName, string endId, string iban, string deposit)
    {

        this.TotalCount = totalCount;
        Random rnd = new Random();
        int iFiles = rnd.Next(4, 50);
        int jStates = rnd.Next(4, 6);

        //AchFileState achFileState = new AchFileState();
        AchFile achFile = new AchFile();
        //this.FileName = achFile.FileName;
        this.FileName = $"F{DateTime.Now.Day}-{DateTime.Now.Hour}-{DateTime.Now.Minute}-{DateTime.Now.Second}";

        if (type == 13)
        {

            StmtRecord StmtRecord = StmtRecord.Create();

            StmtModel StmtModel = StmtModel.Create();




            GenericQueueConversionMessage<StmtRecord> TTTStmtRecords = new GenericQueueConversionMessage<StmtRecord>();
            TTTStmtRecords.Data = StmtRecord;
            TTTStmtRecords.CreateDate = DateTime.Now;
            TTTStmtRecords.OperationType = CtOperationType.Complete;


            GenericQueueConversionMessage<StmtModel> TTTStmtModels = new GenericQueueConversionMessage<StmtModel>();
            TTTStmtModels.Data = StmtModel;
            TTTStmtModels.CreateDate = DateTime.Now;
            TTTStmtModels.OperationType = CtOperationType.Complete;


            //bool _resultQStmtRecords = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject("Alireza").ToString(), "corridor-esb-ach-tr-test1", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);

            //bool resultQStmtRecords = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(TTTStmtRecords).ToString(), "corridor-esb-ach-tr-test1", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);

            bool resultQStmtModels = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(TTTStmtRecords).ToString(), "corridor-esb-ach-tr-test1", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);

            return null;
        }






        if (type == 1)
        {
            for (int i = 0; i < totalCount; i++)
            {
                long ticks = DateTime.Now.Ticks;

                var CreatedFile = achFile.CreateInit(ticks);
                string createdFileJson = CreatedFile.ToJson().ToString();

                var resultfile = await _eventHandler.PublishMessage(null, createdFileJson, "corridor-esb-ach-file-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                var xxtest = 2;
                for (int j = 0; j < 2; j++)
                {
                    var updatedFiles = achFile.CreateNotInit(ticks);
                    string updatedFilesJson = updatedFiles.ToJson().ToString();
                    var resultState = await _eventHandler.PublishMessage(null, updatedFilesJson, "corridor-esb-ach-file-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                }
                //if (i % 2 != 1)corridor-esb-ach-file-test
                //{
                //    for (int j = 0; j < 5; j++)
                //    {
                //        var updatedFiles = achFile.CreateNotInit(ticks);
                //        string updatedFilesJson = updatedFiles.ToJson().ToString();
                //        var resultState = await _eventHandler.PublishMessage(null, updatedFilesJson, "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                //    }
                //    var resultfile = await _eventHandler.PublishMessage(null, createdFileJson, "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                //}
                //else
                //{
                //    var resultfile = await _eventHandler.PublishMessage(null, createdFileJson, "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                //    for (int j = 0; j < 5; j++)
                //    {
                //        var updatedFiles = achFile.CreateNotInit(ticks);
                //        string updatedFilesJson = updatedFiles.ToJson().ToString();
                //        var resultState = await _eventHandler.PublishMessage(null, updatedFilesJson, "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                //    }
                //    
                //}



            }
            return null;
        }
        if (type == 2)
        {
            List<AchPackageItem> items = new List<AchPackageItem>();
            for (int i = 0; i < this.TotalCount; i++)
            {

                AchPackageItem item = new AchPackageItem()
                {
                    TransactionId = $"{this.FileName}-NEW-{DateTime.Now.Minute}-{DateTime.Now.Second}_{DateTime.Now.Ticks}-1",
                    FileName = $"{this.FileName}",
                    InstructionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
                    EndToEndIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}-1",
                    TransactionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
                    Ccy = $"{DateTime.Now.Second}",
                    Amount = 50000,
                    ChargeBearer = $"{DateTime.Now.Second}",
                    DebtorFullName = $"{DateTime.Now.Second}",
                    DebtorAddressLine = $"{DateTime.Now.Second}",
                    DebtorCountry = $"{DateTime.Now.Second}",
                    DebtorIdentification = $"{DateTime.Now.Second}",
                    DebtorIdType = $"{DateTime.Now.Second}",
                    DebtorIBAN = $"{DateTime.Now.Second}",
                    DebtorBIC = $"{DateTime.Now.Second}",
                    CreditorBIC = $"{DateTime.Now.Second}",
                    CreditorFullName = $"{DateTime.Now.Second}",
                    CreditorAddressLine = $"{DateTime.Now.Second}",
                    CreditorCountry = $"{DateTime.Now.Second}",
                    CreditorIdentification = $"{DateTime.Now.Second}",
                    CreditorIdType = $"{DateTime.Now.Second}",
                    CreditorIBAN = $"{DateTime.Now.Second}",
                    RemittanceInformation = $"{DateTime.Now.Second}",
                    CycleNumber = 2,
                };
                items.Add(item);
                AchPackageItem item1 = new AchPackageItem()
                {
                    TransactionId = $"{this.FileName}-NEW-{DateTime.Now.Minute}-{DateTime.Now.Second}_{DateTime.Now.Ticks}-2",
                    FileName = $"{this.FileName}",
                    InstructionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}-{1}",
                    EndToEndIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}-2",
                    TransactionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
                    Ccy = $"{DateTime.Now.Second}",
                    Amount = 50000,
                    ChargeBearer = $"{DateTime.Now.Second}",
                    DebtorFullName = $"{DateTime.Now.Second}",
                    DebtorAddressLine = $"{DateTime.Now.Second}",
                    DebtorCountry = $"{DateTime.Now.Second}",
                    DebtorIdentification = $"{DateTime.Now.Second}",
                    DebtorIdType = $"{DateTime.Now.Second}",
                    DebtorIBAN = $"{DateTime.Now.Second}",
                    DebtorBIC = $"{DateTime.Now.Second}",
                    CreditorBIC = $"{DateTime.Now.Second}",
                    CreditorFullName = $"{DateTime.Now.Second}",
                    CreditorAddressLine = $"{DateTime.Now.Second}",
                    CreditorCountry = $"{DateTime.Now.Second}",
                    CreditorIdentification = $"{DateTime.Now.Second}",
                    CreditorIdType = $"{DateTime.Now.Second}",
                    CreditorIBAN = $"{DateTime.Now.Second}",
                    RemittanceInformation = $"{DateTime.Now.Second}",
                    CycleNumber = 2,
                };
                items.Add(item1);

            }
            var qcmReq = new QueueConversionMessage()
            {
                OperationType = OperationType.NewItem,
                AchPackageRequest = new AchPackage()
                {
                    FileName = this.FileName,
                    TotalCount = this.TotalCount,
                    Items = items
                }
            };

            var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmReq).ToString(), "corridor-esb-tm", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
            return null;
        }
        if (type == 3)
        {
            List<GeneralIssueDocumentResponse> reponses = new List<GeneralIssueDocumentResponse>();
            GeneralIssueDocumentResponse reponseSS = new GeneralIssueDocumentResponse()
            {

                FileName = fileName,
                EndToEndIdentification = endId,
                TransactionId = transId,
                IsSuccess = true,
                Message = "Ha Ha DONE",
                RsCode = 1,
                TransactionDate = "2022-12-12 22:22:22.2365",
                TransactionCode = "TF8",
                DocumentNumber = "DNF8",
                ReasonReject = "RRF8",
                AchReceiptType = AchReceiptType.Normal,
                AchReceiptLabel = AchReceiptLabel.Normal,
                AchState = AchState.Success,
                RequestDateTime = DateTime.Now.AddMinutes(-1),
                ResponseDateTime = DateTime.Now.AddMinutes(-1),
                TotalProgressTime = 100
            };
            reponses.Add(reponseSS);
            var qcmRes1 = new QueueConversionMessage()
            {
                OperationType = OperationType.Complete,
                AchPackageResponse = reponses

            };


            var resultQRes = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmRes1).ToString(), "corridor-esb-ach-pcs", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
            return null;
        }
        if (type == 4)//RejecWriteOnFile
        {
            for (int i = 0; i < totalCount; i++)
            {

                List<FileRejectedTransactions> frts = new List<FileRejectedTransactions>();
                FileRejectedTransactions frt = new FileRejectedTransactions()
                {
                    InsertDate = DateTime.Now,
                    IctFileName = fileName,
                    AchState = AchState.RejectWriteFile,
                    EndToEndIdentification = endId,
                    RctDateTime = DateTime.Now,
                    RctFileName = "RctFileName",
                    RrDateTime = DateTime.Now,
                    RrFileName = "RrFileName",
                    TransactionId = transId,


                };
                frts.Add(frt);
                var frtsReq = new QueueConversionMessage()
                {
                    FileRejectedTransactions = frts
                };

                var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(frtsReq).ToString(), "corridor-esb-ach-tr-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                frts.Clear();
            }
            return null;
        }
        if (type == 5)//Register
        {
            List<AchPackageItem> items = new List<AchPackageItem>();
            for (int i = 0; i < this.TotalCount; i++)
            {

                AchPackageItem item = new AchPackageItem()
                {
                    TransactionId = transId + i,
                    FileName = fileName + i,
                    InstructionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}" + i,
                    EndToEndIdentification = endId,
                    TransactionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}" + i,
                    Ccy = $"{DateTime.Now.Second}",
                    Amount = 50000,
                    ChargeBearer = $"{DateTime.Now.Second}",
                    DebtorFullName = $"{DateTime.Now.Second}",
                    DebtorAddressLine = $"{DateTime.Now.Second}",
                    DebtorCountry = $"{DateTime.Now.Second}",
                    DebtorIdentification = $"{DateTime.Now.Second}",
                    DebtorIdType = $"{DateTime.Now.Second}",
                    DebtorIBAN = $"{DateTime.Now.Second}",
                    DebtorBIC = $"{DateTime.Now.Second}",
                    CreditorBIC = $"{DateTime.Now.Second}",
                    CreditorFullName = $"{DateTime.Now.Second}",
                    CreditorAddressLine = $"{DateTime.Now.Second}",
                    CreditorCountry = $"{DateTime.Now.Second}",
                    CreditorIdentification = $"{DateTime.Now.Second}",
                    CreditorIdType = $"{DateTime.Now.Second}",
                    CreditorIBAN = $"{DateTime.Now.Second}",
                    RemittanceInformation = $"{DateTime.Now.Second}",
                    CycleNumber = 2,
                    AchState = AchState.Register,
                    InsertDate = DateTime.Now,


                };
                items.Add(item);

                var qcmReg = new QueueConversionMessage()
                {
                    OperationType = OperationType.NewItem,
                    AchPackageRequest = new AchPackage()
                    {
                        FileName = this.FileName,
                        TotalCount = this.TotalCount,
                        Items = items
                    }
                };
                var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmReg).ToString(), "corridor-esb-tm", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                items.Clear();

            }
            return null;

        }

        if (type == 6)//InProgress
        {
            List<AchPackageItem> items = new List<AchPackageItem>();
            for (int i = 0; i < this.TotalCount; i++)
            {

                AchPackageItem item = new AchPackageItem()
                {
                    TransactionId = transId + i,
                    FileName = fileName + i,
                    InstructionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
                    EndToEndIdentification = endId + i,
                    TransactionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
                    Ccy = $"{DateTime.Now.Second}",
                    Amount = 50000,
                    ChargeBearer = $"{DateTime.Now.Second}",
                    DebtorFullName = $"{DateTime.Now.Second}",
                    DebtorAddressLine = $"{DateTime.Now.Second}",
                    DebtorCountry = $"{DateTime.Now.Second}",
                    DebtorIdentification = $"{DateTime.Now.Second}",
                    DebtorIdType = $"{DateTime.Now.Second}",
                    DebtorIBAN = $"{DateTime.Now.Second}",
                    DebtorBIC = $"{DateTime.Now.Second}",
                    CreditorBIC = $"{DateTime.Now.Second}",
                    CreditorFullName = $"{DateTime.Now.Second}",
                    CreditorAddressLine = $"{DateTime.Now.Second}",
                    CreditorCountry = $"{DateTime.Now.Second}",
                    CreditorIdentification = $"{DateTime.Now.Second}",
                    CreditorIdType = $"{DateTime.Now.Second}",
                    CreditorIBAN = $"{DateTime.Now.Second}",
                    RemittanceInformation = $"{DateTime.Now.Second}",
                    CycleNumber = 2,
                    AchState = AchState.InProgress,
                    TechnicalAccount = "TechnicalAccount",
                    ShaparakRtsAccount = "ShaparakRtsAccount"

                };
                items.Add(item);
                var qcmReg = new QueueConversionMessage()
                {
                    CreateDate = DateTime.Now,
                    OperationType = OperationType.NewItem,
                    AchPackageRequest = new AchPackage()
                    {
                        FileName = this.FileName,
                        TotalCount = this.TotalCount,
                        Items = items
                    }
                };

                var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmReg).ToString(), "corridor-esb-test2", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                items.Clear();
            }

            return null;
        }
        if (type == 7)//Rejected
        {
            List<GeneralIssueDocumentResponse> reponses = new List<GeneralIssueDocumentResponse>();
            for (int i = 0; i < this.TotalCount; i++)
            {

                GeneralIssueDocumentResponse reponseSS = new GeneralIssueDocumentResponse()
                {

                    FileName = fileName,
                    EndToEndIdentification = $"{endId}-{i}",
                    TransactionId = $"{transId}-{i}",
                    IsSuccess = true,
                    Message = "Ah Ah Rejected",
                    RsCode = 12,
                    TransactionDate = "2022-12-12 22:22:22.2365",
                    TransactionCode = "TF8",
                    DocumentNumber = "DNF8",
                    ReasonReject = "RRF8",
                    AchReceiptType = AchReceiptType.Normal,
                    AchReceiptLabel = AchReceiptLabel.Normal,
                    AchState = AchState.Rejected,
                    RequestDateTime = DateTime.Now.AddMinutes(-1),
                    ResponseDateTime = DateTime.Now.AddMinutes(-1),
                    TotalProgressTime = 100
                };

                reponses.Add(reponseSS);
                var qcmRes1 = new QueueConversionMessage()
                {
                    OperationType = OperationType.Complete,
                    AchPackageResponse = reponses

                };
                CycleDto c = new CycleDto()
                {
                    AchCalendarId = i,
                    FromTime = DateTime.Now,
                    ToTime = DateTime.Now
                };
                var resultQRes = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmRes1).ToString(), "corridor-esb-test2", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                //var resultQRes = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(qcmRes1).ToString(), "corridor-esb-test2", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
                reponses.Clear();
            }
            return null;





        }
        if (type == 8)//RejecCancelByCB
        {
            List<FileRejectedTransactions> frts = new List<FileRejectedTransactions>();
            FileRejectedTransactions frt = new FileRejectedTransactions()
            {
                InsertDate = DateTime.Now,
                IctFileName = fileName,
                AchState = AchState.RejectedAndCanceledByCentralBank,
                EndToEndIdentification = endId,
                RctDateTime = DateTime.Now,
                RctFileName = "RctFileName",
                RrDateTime = DateTime.Now,
                RrFileName = "RrFileName",
                TransactionId = transId,

            };
            frts.Add(frt);
            var frtsReq = new QueueConversionMessage()
            {
                FileRejectedTransactions = frts
            };

            var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(frtsReq).ToString(), "corridor-esb-ach-pcs", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
            return null;
        }
        if (type == 9)//RejecConfirmByCB
        {
            List<FileRejectedTransactions> frts = new List<FileRejectedTransactions>();
            FileRejectedTransactions frt = new FileRejectedTransactions()
            {
                InsertDate = DateTime.Now,
                IctFileName = fileName,
                AchState = AchState.RejectedAndConfirme0dByCentralBank,
                EndToEndIdentification = endId,
                RctDateTime = DateTime.Now,
                RctFileName = "RctFileName",
                RrDateTime = DateTime.Now,
                RrFileName = "RrFileName",
                TransactionId = transId

            };
            frts.Add(frt);
            var frtsReq = new QueueConversionMessage()
            {
                FileRejectedTransactions = frts
            };

            var resultQReq = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(frtsReq).ToString(), "corridor-esb-test1", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
            return null;
        }
        if (type == 10)//switch
        {
            for (int i = 0; i < 1000; i++)
            {
                var result = await _eventHandlerT.PublishMessage(null, GetPayaFee(1, iban, deposit), "corridor-core-paya-fee", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "core-paya-fee", "core-paya-fee-secret", "c", true);
            }

        }
        if (type == 11)
        {

            BnpModel bnp = new BnpModel();
            bnp.Bic = "BKBPIRTHXXX";
            bnp.FileName = "ACHBKBP14032220114030222";
            bnp.DocumentId = "DocumentIdDocumentId";
            bnp.Timestamp = "";
            bnp.PaySys = "";
            bnp.Type = "";
            bnp.BusinessDay = "";
            bnp.SettlementNdx = "";
            bnp.MnpCcy = "";
            bnp.MnpText = "";
            bnp.MnPconsideringCapCcy = "";
            bnp.MnPconsideringCapText = "";
            bnp.MnpCapCcy = "";
            bnp.MnpCapText = "";
            bnp.PositionCreditCount = "";
            bnp.PositionCreditSumCcy = "";
            bnp.PositionCreditSumText = "";
            bnp.PositionDebitCount = "";
            bnp.PositionDebitSumCcy = "";
            bnp.PositionDebitSumText = "";





        }
        if (type == 12)
        {
            KafkaCtStateModel a = new KafkaCtStateModel();
            a.AchCtState = AchCtState.RejectByCbiBankAndIssuedToTempCreditors;
            a.ReasonReject = "RR_1_MASL";
            a.TransactionId = "C5163-E6a9c178ba9b64176a608d1e870f6909b-20240703114702465-3368";
            a.FileName = "FN";
            a.InsertDate = DateTime.Now;
            a.EndToEndIdentification = "EndToEndIdentification";
            a.TransactionIdentification = "TransactionIdentification";
            a.OriginalTransactionId = "OriginalTransactionId";
            a.FileDate = DateTime.Now;
            a.CycleNumber = 1;
            a.CycleDate = DateTime.Now;
            a.TransactionDate = "1403/09/24 - 19:26:39";
            a.TransactionCode = "TransactionCode_1";
            a.IsSuccess = true;
            a.Message = "Message";
            a.RsCode = 1;
            a.DocumentNumber = "DocumentNumber";
            a.UniqueId = "UniqueId";






            GenericQueueConversionMessage<KafkaCtStateModel> TTT = new GenericQueueConversionMessage<KafkaCtStateModel>();
            TTT.Data = a;
            TTT.CreateDate = DateTime.Now;
            TTT.OperationType = CtOperationType.Complete;



            var result = await _eventHandler.PublishMessage(null, JsonConvert.SerializeObject(TTT).ToString(), "corridor-esb-ach-tr-dup-state-test1", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        }




        //List<AchPackageItem> items = new List<AchPackageItem>();
        //for (int i = 0; i < this.TotalCount; i++)
        //{
        //
        //    AchPackageItem item = new AchPackageItem()
        //    {
        //        TransactionId = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}-{DateTime.Now.Ticks.ToString()}",
        //        FileName = $"{this.FileName}",
        //        InstructionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        EndToEndIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        TransactionIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        Ccy = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        Amount = 50000,
        //        ChargeBearer = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorFullName = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorAddressLine = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorCountry = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorIdType = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorIBAN = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        DebtorBIC = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorBIC = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorFullName = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorAddressLine = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorCountry = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorIdentification = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorIdType = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CreditorIBAN = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        RemittanceInformation = $"{this.FileName}-{DateTime.Now.Minute}-{DateTime.Now.Second}",
        //        CycleNumber = 2,
        //    };
        //    items.Add(item);
        //
        //}
        //var qcmReq = new QueueConversionMessage()
        //{
        //    OperationType = OperationType.NewItem,
        //    AchPackageRequest = new AchPackage()
        //    {
        //        FileName = this.FileName,
        //        TotalCount = this.TotalCount,
        //        UniqId = Guid.NewGuid().ToString(),
        //        Items = items
        //    }
        //};
        //
        ////var qcmReq1 = new QueueConversionMessage()
        ////{
        ////    OperationType = OperationType.NewItem,
        ////    AchPackageRequest = new AchPackage()
        ////    {
        ////        FileName = this.FileName,
        ////        TotalCount = this.TotalCount,
        ////        UniqId = Guid.NewGuid().ToString(),
        ////        Items = items
        ////    }
        ////};
        ////var qcmReq2 = new QueueConversionMessage()
        ////{
        ////    OperationType = OperationType.NewItem,
        ////    AchPackageRequest = new AchPackage()
        ////    {
        ////        FileName = this.FileName,
        ////        TotalCount = this.TotalCount,
        ////        UniqId = Guid.NewGuid().ToString(),
        ////        Items = items
        ////    } 
        ////};
        //
        //
        //List<GeneralIssueDocumentResponse> reponses = new List<GeneralIssueDocumentResponse>();
        //GeneralIssueDocumentResponse reponseSS = new GeneralIssueDocumentResponse()
        //{
        //
        //    FileName = "F37",
        //    TransactionId = "F14-41-14-638460060747970310",
        //    IsSuccess = true,
        //    Message = "Ha Ha DONE",
        //    RsCode = 1,
        //    TransactionDate = "2022-12-12 22:22:22.2365",
        //    TransactionCode = "TF8",
        //    DocumentNumber = "DNF8",
        //    ReasonReject = "RRF8",
        //    AchReceiptType = AchReceiptType.Normal,
        //    AchReceiptLabel = AchReceiptLabel.Normal,
        //    AchState = AchState.Success,
        //    RequestDateTime = DateTime.Now.AddMinutes(-1),
        //    ResponseDateTime = DateTime.Now.AddMinutes(-1),
        //    TotalProgressTime = 100
        //};
        //GeneralIssueDocumentResponse reponseFF = new GeneralIssueDocumentResponse()
        //{
        //
        //    FileName = "F37",
        //    TransactionId = "F8-54-8-638460068480856768",
        //    IsSuccess = false,
        //    Message = "Ey Baba Core RIDE",
        //    RsCode = 1735,
        //    TransactionDate = "2022-12-12 22:22:22.2365",
        //    TransactionCode = "TF8",
        //    DocumentNumber = "DNF8",
        //    ReasonReject = "RRF8",
        //    AchReceiptType = AchReceiptType.Normal,
        //    AchReceiptLabel = AchReceiptLabel.Normal,
        //    AchState = AchState.Failed,
        //    RequestDateTime = DateTime.Now.AddMinutes(-2),
        //    ResponseDateTime = DateTime.Now.AddMinutes(-2),
        //    TotalProgressTime = 100
        //};
        //
        //reponses.Add(reponseFF);
        //reponses.Add(reponseSS);
        //var qcmRes1 = new QueueConversionMessage()
        //{
        //    OperationType = OperationType.Complete,
        //    AchPackageResponse = reponses
        //
        //};
        //
        //
        //var resultQRes= await _eventHandler.PublishMessage(null, qcmRes1.ToJson().ToString(), "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        //var resultQReq = await _eventHandler.PublishMessage(null, qcmReq.ToJson().ToString(), "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        ////var resultQReq1 = await _eventHandler.PublishMessage(null, qcmReq1.ToJson().ToString(), "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        ////var resultQReq2 = await _eventHandler.PublishMessage(null, qcmReq2.ToJson().ToString(), "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        ////for (int i = 0; i < 100; i++)
        ////{
        ////    var resultQReqResNull = await _eventHandler.PublishMessage(null, qcmReqResNull.ToJson().ToString(), "corridor-esb-test", "10.100.8.81:9093,10.100.8.82:9093,10.100.8.83:9093", "esb", "esb-secret", "esb", false);
        ////}
        //
        //
        //if (resultQRes)
        //    return qcmRes1;
        //else
        //    return null;

        return null;

    }





}
[JsonSchema("value")]
public class ChildMessage// : IKafkaAbstractMessage
{
    [JsonProperty("producerCode")]
    public string ProducerCode { get; set; }

    [JsonProperty("responseTopic")]
    public string ResponseTopic { get; set; }

    [JsonProperty("version")]
    public int Version { get; set; }

    [JsonProperty("eventUid")]
    public string EventUid { get; set; }

    [JsonProperty("tags")]

    public string[] Tags { get; set; }

    [JsonProperty("dateTime")]
    public long DateTime { get; set; }


    [JsonProperty("shaba")]
    public string Shaba { get; set; }

    [JsonProperty("amount")]
    public long? Amount { get; set; }

    [JsonProperty("feeAmount")]
    public long? FeeAmount { get; set; }

    [JsonProperty("deposit")]
    public string Deposit { get; set; }

    [JsonProperty("uid")]
    public string Uid { get; set; }

    [JsonProperty("traceNumber")]
    public string TraceNumber { get; set; }

    [JsonProperty("dueDate")]
    public string DueDate { get; set; }
}












































#region QCM
public class QueueConversionMessage
{
    public string UniqId { get; set; }

    public OperationType OperationType { get; set; }

    public List<AchPackageAck> AchPackagesAck { get; set; }

    public List<AchRejectItem> RejectItems { get; set; }

    public List<GeneralIssueDocumentResponse> AchPackageResponse { get; set; }

    public List<FileRejectedTransactions> FileRejectedTransactions { get; set; }

    public AchPackage AchPackageRequest { get; set; }

    public List<AchSettlementContract> SettlementContracts { get; set; }

    public DateTime CreateDate { get; set; }

    public List<CalendarDto> Cycles { get; set; }

    public SearchCalendarDto SearchCycle { get; set; }

    public static QueueConversionMessage Create(OperationType operationType, List<AchPackageAck> achPackagesAck, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            AchPackagesAck = achPackagesAck,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, List<AchRejectItem> achRejectItem, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            RejectItems = achRejectItem,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, List<FileRejectedTransactions> rejectedTransactions, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            FileRejectedTransactions = rejectedTransactions,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, AchPackage achPackageRequest, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            AchPackageRequest = achPackageRequest,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, List<GeneralIssueDocumentResponse> achPackageResponse, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            AchPackageResponse = achPackageResponse,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, GeneralIssueDocumentResponse achPackageResponse, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            AchPackageResponse = new List<GeneralIssueDocumentResponse> { achPackageResponse },
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, List<AchSettlementContract> settlementContracts, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            SettlementContracts = settlementContracts,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, List<CalendarDto> cycles, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            Cycles = cycles,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }

    public static QueueConversionMessage Create(OperationType operationType, SearchCalendarDto searchCycle, string uniqId = null)
    {
        return new QueueConversionMessage
        {
            OperationType = operationType,
            SearchCycle = searchCycle,
            CreateDate = DateTime.Now,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId
        };
    }
}
public class AchSettlementContract
{
    public string Iban { get; set; }

    public string PspCodes { get; set; }

    public DateTime ApplyDateFrom { get; set; }

    public DateTime ApplyDateTo { get; set; }

    public bool Enable { get; set; }
}
public class AchPackage
{
    public int TotalCount { get; set; }

    public string FileName { get; set; }

    public AchReceiptPackageState State { get; set; }

    public List<AchPackageItem> Items { get; set; }

    public static AchPackage Create(string fileName, int totalCount, List<AchPackageItem> items)
    {
        return new AchPackage
        {
            FileName = fileName,
            TotalCount = totalCount,
            Items = items
        };
    }

    public static AchPackage Create(QueueConversionMessage message)
    {
        if (message?.AchPackageRequest == null) return null;

        return new AchPackage
        {
            FileName = message.AchPackageRequest.FileName,
            TotalCount = message.AchPackageRequest.TotalCount,
            Items = message.AchPackageRequest.Items
        };
    }
}
public class BaseEntity
{
    [JsonProperty("Insert_Date")]
    public DateTime InsertDate { get; set; } = DateTime.Now;
}
public class AchPackageItem : BaseEntity
{
    public string TechnicalAccount { get; set; }
    public string ShaparakRtsAccount { get; set; }
    [JsonProperty("TRANSACTION_ID")]
    public string TransactionId { get; set; }

    [JsonProperty("FILE_NAME")]
    public string FileName { get; set; }

    [JsonProperty("INSTRUCTION_IDENTIFICATION")]
    public string InstructionIdentification { get; set; }

    [JsonProperty("ENDTOEND_IDENTIFICATION")]
    public string EndToEndIdentification { get; set; }

    [JsonProperty("TRANSACTION_IDENTIFICATION")]
    public string TransactionIdentification { get; set; }

    [JsonProperty("CCY")]
    public string Ccy { get; set; }

    [JsonProperty("AMOUNT")]
    public decimal? Amount { get; set; }

    [JsonProperty("CHARGE_BEARER")]
    public string ChargeBearer { get; set; }

    [JsonProperty("DEBTOR_FULL_NAME")]
    public string DebtorFullName { get; set; }

    [JsonProperty("DEBTOR_ADDRESS_LINE")]
    public string DebtorAddressLine { get; set; }

    [JsonProperty("DEBTOR_COUNTRY")]
    public string DebtorCountry { get; set; }

    [JsonProperty("DEBTOR_IDENTIFICATION")]
    public string DebtorIdentification { get; set; }

    [JsonProperty("DEBTOR_ID_TYPE")]
    public string DebtorIdType { get; set; }

    [JsonProperty("DEBTOR_IBAN")]
    public string DebtorIBAN { get; set; }

    [JsonProperty("DEBTOR_BIC")]
    public string DebtorBIC { get; set; }

    [JsonProperty("CREDITOR_BIC")]
    public string CreditorBIC { get; set; }

    [JsonProperty("CREDITOR_FULL_NAME")]
    public string CreditorFullName { get; set; }

    [JsonProperty("CREDITOR_ADDRESS_LINE")]
    public string CreditorAddressLine { get; set; }

    [JsonProperty("CREDITOR_COUNTRY")]
    public string CreditorCountry { get; set; }

    [JsonProperty("CREDITOR_IDENTIFICATION")]
    public string CreditorIdentification { get; set; }

    [JsonProperty("CREDITOR_ID_TYPE")]
    public string CreditorIdType { get; set; }

    [JsonProperty("CREDITOR_IBAN")]
    public string CreditorIBAN { get; set; }

    [JsonProperty("REMITTANCE_INFORMATION")]
    public string RemittanceInformation { get; set; }

    [JsonProperty("CYCLE_NUMBER")]
    public int CycleNumber { get; set; }

    [JsonProperty("ACH_RECEIPT_TYPE")]
    public AchReceiptType AchReceiptType { get; set; }

    [JsonProperty("Counts")]
    public float RetryCount { get; set; }

    [JsonProperty("RESPONSE_DATE_TIME")]
    public string ResponseDateTime { get; set; }

    [JsonProperty("ACH_STATE")]
    public AchState AchState { get; set; }

    [JsonProperty("INSTRUCTED_AGENT_BIC")]
    public string InstructedAgentBic { get; set; }

    [JsonProperty("INSTRUCTING_AGENT_BIC")]
    public string InstructingAgentBic { get; set; }

    [JsonProperty("PAYMENT_TYPE_SERVICE_LEVEL")]
    public string PaymentTypeServiceLevel { get; set; }

    [JsonProperty("INSERT_DATE")]
    public DateTime InsertDate { get; set; }



    public static AchPackageItem Create(AchPackageItem achPackageItem, AchState achState)
    {
        return new AchPackageItem()
        {
            AchReceiptType = achPackageItem.AchReceiptType,
            TransactionId = achPackageItem.TransactionId,
            FileName = achPackageItem.FileName,
            TransactionIdentification = achPackageItem.TransactionIdentification,
            Amount = achPackageItem.Amount,
            RemittanceInformation = achPackageItem.RemittanceInformation,
            InstructionIdentification = achPackageItem.InstructionIdentification,
            Ccy = achPackageItem.Ccy,
            ChargeBearer = achPackageItem.ChargeBearer,
            CreditorAddressLine = achPackageItem.CreditorAddressLine,
            CreditorBIC = achPackageItem.CreditorBIC,
            CreditorCountry = achPackageItem.CreditorCountry,
            CreditorFullName = achPackageItem.CreditorFullName,
            CreditorIBAN = achPackageItem.CreditorIBAN,
            CreditorIdentification = achPackageItem.CreditorIdentification,
            CreditorIdType = achPackageItem.CreditorIdType,
            CycleNumber = achPackageItem.CycleNumber,
            DebtorAddressLine = achPackageItem.DebtorAddressLine,
            DebtorBIC = achPackageItem.DebtorBIC,
            DebtorCountry = achPackageItem.DebtorCountry,
            DebtorFullName = achPackageItem.DebtorFullName,
            DebtorIBAN = achPackageItem.DebtorIBAN,
            DebtorIdentification = achPackageItem.DebtorIdentification,
            DebtorIdType = achPackageItem.DebtorIdType,
            EndToEndIdentification = achPackageItem.EndToEndIdentification,
            InsertDate = achPackageItem.InsertDate,
            AchState = achState,
            InstructedAgentBic = achPackageItem.InstructedAgentBic,
            InstructingAgentBic = achPackageItem.InstructingAgentBic,
            PaymentTypeServiceLevel = achPackageItem.PaymentTypeServiceLevel
        };
    }

}
public enum AchReceiptPackageState
{
    Receiving,
    Labeling,
    Complete
}
public class GeneralIssueDocumentResponse : BaseEntity
{
    public string FileName { get; set; }

    public string TransactionId { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public int RsCode { get; set; }

    public string TransactionDate { get; set; }

    public string TransactionCode { get; set; }

    public string DocumentNumber { get; set; }

    public string ReasonReject { get; set; }

    public AchReceiptType AchReceiptType { get; set; }

    public AchReceiptLabel AchReceiptLabel { get; set; }

    public AchState AchState { get; set; }

    public DateTime RequestDateTime { get; set; }

    public DateTime ResponseDateTime { get; set; }

    public double TotalProgressTime { get; set; }

    public bool IsDuplicate { get; set; }

    public string RequestId { get; set; }

    public string Iban { get; set; }

    public long Amount { get; set; }

    public long FeeAmount { get; set; }

    public string EndToEndIdentification { get; set; }

    public static GeneralIssueDocumentResponse Create(GeneralClaim claim, CoreIssueDocSingleResponse issueDoc, string reqId)
    {
        var dateTimeNow = DateTime.Now;
        return new GeneralIssueDocumentResponse
        {
            IsSuccess = issueDoc.IsSuccess,
            Message = issueDoc.Message,
            RsCode = issueDoc.RsCode,
            TransactionId = issueDoc.TransactionId,
            DocumentNumber = issueDoc.DocumentNumber,
            TransactionCode = issueDoc.TransactionCode,
            TransactionDate = issueDoc.TransactionDate,
            AchReceiptType = claim.AchReceiptType,
            AchReceiptLabel = claim.AchReceiptLabel,
            RequestDateTime = claim.RequestDateTime,
            IsDuplicate = issueDoc.IsDuplicate,
            ResponseDateTime = dateTimeNow,
            TotalProgressTime = (dateTimeNow - claim.RequestDateTime).TotalMilliseconds,
            RequestId = reqId,
            FileName = claim.FileName,
            Amount = claim.Amount,
            Iban = claim.Iban,
            EndToEndIdentification = claim.EndToEndId,
            FeeAmount = claim.FeeAmount,
        };
    }

    public static GeneralIssueDocumentResponse Create(GeneralClaim claim, PodIssueDocSingleResponse issueDoc, string reqId)
    {
        var dateTimeNow = DateTime.Now;
        return new GeneralIssueDocumentResponse
        {
            IsSuccess = issueDoc.IsSuccess,
            Message = issueDoc.Message,
            RsCode = issueDoc.RsCode,
            TransactionId = issueDoc.ResultData?.TransactionId,
            AchReceiptType = claim.AchReceiptType,
            AchReceiptLabel = claim.AchReceiptLabel,
            RequestDateTime = claim.RequestDateTime,
            IsDuplicate = issueDoc.IsDuplicate,
            ResponseDateTime = dateTimeNow,
            TotalProgressTime = (dateTimeNow - claim.RequestDateTime).TotalMilliseconds,
            RequestId = issueDoc.RequestId,
            FileName = claim.FileName,
            Amount = claim.Amount,
            Iban = claim.Iban,
            EndToEndIdentification = claim.EndToEndId,
            FeeAmount = claim.FeeAmount,
        };
    }
}
public class CoreIssueDocBatchResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public int RsCode { get; set; }

    public List<CoreIssueDocSingleResponse> ResultData { get; set; }
}
public class FileRejectedTransactions
{
    public string RejectReason { get; set; }
    public bool IsDuplicate { get; set; }
    public string RctFileName { get; set; }
    public string RrFileName { get; set; }
    public string TransactionId { get; set; }

    [JsonProperty("ENDTOEND_IDENTIFICATION")]
    public string EndToEndIdentification { get; set; }
    public string IctFileName { get; set; }
    public DateTime RctDateTime { get; set; }
    public DateTime RrDateTime { get; set; }
    public AchState AchState { get; set; }
    public DateTime InsertDate { get; set; }
}
public class CoreIssueDocSingleResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public int RsCode { get; set; }

    public string TransactionDate { get; set; }

    public string TransactionId { get; set; }

    public string TransactionCode { get; set; }

    public string DocumentNumber { get; set; }

    public AchReceiptType AchReceiptType { get; set; }

    public string RequestId { get; set; }

    public string FileName { get; set; }

    public bool IsDuplicate { get; set; }
}
public class PodIssueDocBatchResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public int? RsCode { get; set; }

    public List<PodIssueDocSingleResponse> ResultData { get; set; }
}

public class PodIssueDocSingleResponse
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public int RsCode { get; set; }

    public AchReceiptType AchReceiptType { get; set; }

    public string FileName { get; set; }

    public bool IsDuplicate { get; set; }

    public string RequestId { get; set; }

    public PodIssueDocResult ResultData { get; set; }
}

public class PodIssueDocResult
{
    public string TransactionId { get; set; }
}
public class GeneralClaim
{
    public string UniqId { get; set; }

    public string FileName { get; set; }

    public AchReceiptLabel AchReceiptLabel { get; set; }

    public AchReceiptType AchReceiptType { get; set; }

    public DateTime RequestDateTime { get; set; }

    public string TransactionId { get; set; }

    public string Iban { get; set; }

    public long Amount { get; set; }

    public long FeeAmount { get; set; }

    public string EndToEndId { get; set; }
}
public enum AchState
{
    Register,
    InProgress,
    Success,
    Rejected,
    RejectWriteFile,
    RejectedAndCanceledByCentralBank,
    RejectedAndConfirme0dByCentralBank,
    RejectedByDuplicate
}

public enum LocalAchState
{
    Unsucess,
    Rejecting,
    FmSendToPm,
    PmAck,
}
public enum AchReceiptType
{
    None,
    Normal,
    Pod,
    Shaparak,
    ShaparakRealTime
}
public enum AchReceiptLabel
{
    None,
    Normal,
    Single
}
public class AchRejectItem
{
    public string FileName { get; set; }

    public string TransactionId { get; set; }

    public string ReasonReject { get; set; }

    public string Message { get; set; }

    public AchReceiptType AchReceiptType { get; set; }

    public static AchRejectItem Create(GeneralIssueDocumentResponse generalIssue)
    {
        return new AchRejectItem
        {
            FileName = generalIssue.FileName,
            TransactionId = generalIssue.TransactionId,
            Message = generalIssue.Message,
            AchReceiptType = generalIssue.AchReceiptType
        };
    }

    public static List<AchRejectItem> Create(List<GeneralIssueDocumentResponse> generalIssues)
    {
        return generalIssues.Select(Create).ToList();
    }
}
public class AchPackageAck
{
    public string FileName { get; set; }

    public string TransactionId { get; set; }

    public static AchPackageAck Create(string fileName, string trxId)
    {
        return new AchPackageAck
        {
            FileName = fileName,
            TransactionId = trxId
        };
    }

    public static List<AchPackageAck> Create(List<AchPackageItem> achPackageItems)
    {
        return achPackageItems.Select(s => Create(s.FileName, s.TransactionId)).ToList();
    }
}
public enum OperationType
{
    NewItem,
    Confirm,
    Duplicate,
    Repeat,
    Reject,
    Complete,
    SettelmentContract,
    GetCycles
}
public class CalendarDto
{
    public long Id { get; set; }

    public DateTime DayDate { get; set; }

    public List<CycleDto> Cycles { get; set; }
}
public class SearchCalendarDto
{
    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
public class CycleDto
{
    public DateTime FromTime { get; set; }

    public DateTime ToTime { get; set; }

    public long AchCalendarId { get; set; }
}

public enum CtOperationType
{
    NewItem = 0,
    Confirm = 1,
    Duplicate = 2,
    Repeat = 3,
    Reject = 4,
    Complete = 5,


    CtRegister = 6,
    CtRegisterInquiry = 7,
    CtVerify = 8,
    CtReverse = 9

}

public class GenericQueueConversionMessage<T>
{
    [JsonProperty("UniqId")]
    public string UniqId { get; set; }

    [JsonProperty("OperationType")]
    public CtOperationType OperationType { get; set; }

    [JsonProperty("Data")]
    public T Data { get; set; }

    [JsonProperty("CreateDate")]
    public DateTime CreateDate { get; set; }

    public static Task<GenericQueueConversionMessage<T>> Create(CtOperationType operationType, T data = default, string uniqId = null)
    {
        return Task.FromResult(new GenericQueueConversionMessage<T>
        {
            OperationType = operationType,
            Data = data,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId,
            CreateDate = DateTime.Now
        });
    }

    public static Task<GenericQueueConversionMessage<T>> Create(CtOperationType operationType, string uniqId = null, T data = default)
    {
        return Task.FromResult(new GenericQueueConversionMessage<T>
        {
            OperationType = operationType,
            Data = data,
            UniqId = uniqId == null ? Guid.NewGuid().ToString().Replace("-", "") : uniqId,
            CreateDate = DateTime.Now
        });
    }
}
//public enum CtOperationType
//{
//    NewItem = 0,
//    Confirm = 1,
//    Duplicate = 2,
//    Repeat = 3,
//    Reject = 4,
//    Complete = 5,


//    CtRegister = 6,
//    CtRegisterInquiry = 7,
//    CtVerify = 8,
//    CtReverse = 9

//}
public class BnpModel
{
    public string FileName { get; set; }
    public string DocumentId { get; set; }
    public string Timestamp { get; set; }
    public string PaySys { get; set; }
    public string Bic { get; set; }
    public string Type { get; set; }
    public string BusinessDay { get; set; }
    public string SettlementNdx { get; set; }
    public string MnpCcy { get; set; }
    public string MnpText { get; set; }
    public string MnPconsideringCapCcy { get; set; }
    public string MnPconsideringCapText { get; set; }
    public string MnpCapCcy { get; set; }
    public string MnpCapText { get; set; }
    public string PositionCreditCount { get; set; }
    public string PositionCreditSumCcy { get; set; }
    public string PositionCreditSumText { get; set; }
    public string PositionDebitCount { get; set; }
    public string PositionDebitSumCcy { get; set; }
    public string PositionDebitSumText { get; set; }
    public List<BnpRecord> BnpRecords { get; set; }

}
public class KafkaCtStateModel
{
    [JsonProperty("REASON_REJECT")]
    public string ReasonReject { get; set; }
    [JsonProperty("TRANSACTION_ID")]
    public string TransactionId { get; set; }
    [JsonProperty("FILE_NAME")]
    public string FileName { get; set; }
    [JsonProperty("ACHCT_STATE")]
    public AchCtState AchCtState { get; set; }
    [JsonProperty("INSERT_DATE")]
    public DateTime InsertDate { get; set; }
    [JsonProperty("ENDTOEND_IDENTIFICATION")]
    public string EndToEndIdentification { get; set; }
    [JsonProperty("TRANSACTION_IDENTIFICATION")]
    public string TransactionIdentification { get; set; }
    [JsonProperty("ORIGINAL_TRANSACTION_ID")]
    public string OriginalTransactionId { get; set; }
    [JsonProperty("FILE_DATE")]
    public DateTime FileDate { get; set; }
    [JsonProperty("CYCLE_NUMBER")]
    public int CycleNumber { get; set; }
    [JsonProperty("CYCLE_DATE")]
    public DateTime CycleDate { get; set; }

    [JsonProperty("TRANSACTION_DATE")]
    public string TransactionDate { get; set; }
    [JsonProperty("TRANSACTION_CODE")]
    public string TransactionCode { get; set; }
    [JsonProperty("IS_SUCCESS")]
    public bool? IsSuccess { get; set; }
    [JsonProperty("MESSAGE")]
    public string Message { get; set; }
    [JsonProperty("RS_CODE")]
    public int? RsCode { get; set; }
    [JsonProperty("DOCUMENT_NUMBER")]
    public string DocumentNumber { get; set; }
    [JsonProperty("UNIQUE_ID")]
    public string UniqueId { get; set; }
}


public class BnpRecord
{
    public string FileName { get; set; }
    public string Currency { get; set; }
    public string Text { get; set; }
    public string BIC { get; set; }
    public string InflowCount { get; set; }
    public string InflowSumCurrency { get; set; }
    public string InflowSumText { get; set; }
    public string OutflowCount { get; set; }
    public string OutflowSumCurrency { get; set; }
    public string OutflowSumText { get; set; }
    public string BnpPropCurrency { get; set; }
    public string BnpPropText { get; set; }
}
public enum AchCtState
{
    [Description("ثبت شده")]
    Register = 0,
    [Description("تایید شده")]
    Verify = 1,
    [Description("لغو شده")]
    Cancel = 2,
    [Description("نوشته شده در فایل")]
    WriteFile = 3,
    [Description("تایید شده توسط بانک مرکزی")]
    ConfirmedByCentralBank = 4,
    [Description("رد شده توسط بانک مرکزی")]
    RejectByCentralBank = 5,
    [Description("رد شده توسط بانک مقصد")]
    RejectByDestinationBank = 6,
    [Description("رد شده توسط بانک مرکزی-عدم ثبت سند")]
    RejectByCentralBankAndNotIssued = 7,
    [Description("رد شده توسط بانک مقصد-عدم ثبت سند")]
    RejectByDestinationBankAndNotIssued = 8,
    [Description("رد شده توسط بانک مقصد-واریز به بستانکاران موقت")]
    RejectByDestinationBankAndIssuedToTempCreditors = 9,
    [Description("رد شده توسط بانک مرکزی-واریز به بستانکاران موقت")]
    RejectByCbiBankAndIssuedToTempCreditors = 10,
    [Description(" رد شده توسط بانک مرکزی - دارای خطای فرمت")]
    RejectByCentralBankFormatError = 11,
    [Description("لغو شده توسط شعبه")]
    RejectByBranch = 12,

}
#endregion


