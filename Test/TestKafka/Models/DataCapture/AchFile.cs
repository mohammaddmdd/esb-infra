namespace TestKafka.Models.DataCapture
{
    public enum FileStates
    {
        FileDetected,
        TransferedToServer,
        Decoded,
        Rejected,
        CsvGenerated,
        Uploaded,
        Processing,
        Compeleted,
        Failed,
        FileCreated,
        FileEncoded,
        FileDecoded,
        Downloaded
    }
    public enum FileType
    {
        ICT = 1,
        CT = 2,
        IRCT = 3,
        RCT = 4,
        RR = 5,
        STMT = 6,
        REJ = 7,
        REG = 8,
        LOD = 9,
        BNP = 10,
    }

    public enum PayaStates
    {
        FmsRegistered,
        PmsRegistered,
        InProgress,
        Failed,
        Succeed,
        TimeOut,
        Rejected
    }
    public class AchFile
    {
        public string FileName { get; set; }
        public string MessageIdentification { get; set; }
        public DateTime CreationDateTime { get; set; }
        public int? NumberOfTransactions { get; set; }
        public string TotalInterBankSettlementCcy { get; set; }
        public string TotalInterBankSettlementText { get; set; }
        public string InterBankSettlementDate { get; set; }
        public string SettlementMethod { get; set; }
        public string PaymentTypeServiceLevel { get; set; }
        public FileStates FileState { get; set; }
        public FileType FileType { get; set; }
        public string InputPath { get; set; }
        public string OutputPath { get; set; }
        public int? NumberOfRejections { get; set; }
        public int? NumberOfDuplications { get; set; }
        public DateTime InsertDate { get; set; } = DateTime.Now;
        //public string FileName { get; set; }

        //public string MessageIdentification { get; set; }

        //public DateTime CreationDateTime { get; set; }

        //public string NumberOfTransactions { get; set; }

        //public string TotalInterBankSettlementCcy { get; set; }

        //public string TotalInterBankSettlementText { get; set; }

        //public string InterBankSettlementDate { get; set; }

        //public string SettlementMethod { get; set; }

        //public string PaymentTypeServiceLevel { get; set; }

        //public int FileType { get; set; }

        //public int FileState { get; set; }

        //public string InputPath { get; set; }

        //public string OutputPath { get; set; }

        //public DateTime UpdateDateTime { get; set; }

        //public DateTime InsertDate { get; set; }
        //public int? NumberOfRejections { get; set; }
        //public int? NumberOfDuplications { get; set; }

        public AchFile CreateInit(long num)
        {
            return new AchFile()
            {
                FileName = $"F_N_{num.ToString()}",
                MessageIdentification = "m1",
                CreationDateTime = DateTime.Now,
                NumberOfTransactions = 100,
                TotalInterBankSettlementCcy = "cc1",
                TotalInterBankSettlementText = "to1",
                InterBankSettlementDate = "in1",
                SettlementMethod = "se1",
                PaymentTypeServiceLevel = "pa1",
                FileState = FileStates.FileDetected,
                FileType = FileType.CT,
                InputPath = "ip",
                OutputPath = "op",
                InsertDate = DateTime.Now,
                NumberOfDuplications = 0,
                NumberOfRejections = 0
            };
        }

        public AchFile CreateNotInit(long num)
        {

            Random rnd = new Random();
            int state = rnd.Next(1, 10);
            return new AchFile()
            {


                FileName = $"F_N_{num.ToString()}",
                MessageIdentification = "m1",
                CreationDateTime = DateTime.Now,
                NumberOfTransactions = 100,
                TotalInterBankSettlementCcy = "cc1",
                TotalInterBankSettlementText = "to1",
                InterBankSettlementDate = "in1",
                SettlementMethod = "se1",
                PaymentTypeServiceLevel = "pa1",
                FileState = FileStates.Compeleted,
                FileType = FileType.ICT,
                InputPath = "ip",
                OutputPath = "op",
                InsertDate = DateTime.Now,
                NumberOfDuplications = 1,
                NumberOfRejections = 10
            };
        }
    }
}