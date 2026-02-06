using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RequestGenerator
{
    public class Program
    {
        static void Main(string[] args)
        {
            var count = 1000000;
            var request = new Request()
            {
                CustomerNumber= "409133", 
                RefundDeposit= "1.10.409133.2",
                SourceDeposit = "1.10.409133.2",
                TransactionId = Guid.NewGuid().ToString("N"), 
                SourceDepositCommission= "1.10.409133.2",
                
                DiscountPercent = 0,
                DocumentItems = new List<DocumentItem>()
            };
            for (int i = 1; i < count; i++)
            {
                var r = new Random();
                request.DocumentItems.Add(new DocumentItem()
                {
                    Amount =r.Next(550000000, 990000000),
                    Description = "testItem",
                    DestinationIban = "IR270220180205112452320001",
                    LineNumber = i,
                    RecieverFullName = "Mohsen Hatamikia",
                    TransactionDate = 14010321,
                    TransactionBillNumber= null
                });
                Console.WriteLine($"Line {i}, generated!");
            }
           var json =  JsonConvert.SerializeObject(request);

            File.WriteAllText($@"D:\GroupPaymentFile\{request.TransactionId}.txt", json); 
           // File.WriteAllText($@"D:\GroupPaymentFile\{request.TrackerId}-base64.txt", Convert.ToBase64String(Encoding.UTF8.GetBytes(json)));

            Console.WriteLine("FileCreate");

            Console.ReadLine();
        }
    }
    public class Request
    {
        public string TransactionId { get; set; }
        public string CustomerNumber { get; set; }
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string SourceDepositCommission { get; set; }
        public string ThresholdAmount { get; set; }
        public List<DocumentItem> DocumentItems { get; set; }
        public int DiscountPercent { get; internal set; }
    }

    public class DocumentItem
    {
        public int LineNumber { get; set; }
        public long Amount { get; set; }
        public string DestinationIban { get; set; }
        public int TransactionDate { get; set; }
        public string TransactionBillNumber { get; set; }
        public string RecieverFullName { get; set; }
        public string Description { get; set; }

    }
}
