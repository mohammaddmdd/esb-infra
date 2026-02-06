using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DeathInquiryCaller
{
    partial class Program
    {
        static void Main(string[] args)
        {

            var utility = new Utility();

            try
            {
                //var count = Convert.ToInt32(args[0]);
                //var request = new Request()
                //{
                //    CustomerNumber = "10336",
                //    RefundDeposit = "201.10.10336.5",
                //    SourceDeposit = "201.10.10336.5",
                //    TrackerId = Guid.NewGuid().ToString("N"),
                //    SourceDepositCommission = "201.10.10336.5",
                //    DocumentItems = new List<DocumentItem>()
                //};




                //for (int i = 1; i <= count; i++)
                //{
                //    //request.DocumentItems.Add(new DocumentItem()
                //    //{
                //    //    Amount = 10000000,
                //    //    Description = "Test",
                //    //    DestinationIban = "IR270220180205112452320001",
                //    //    LineNumber = i,
                //    //    RecieverFullName = "Mohsen Hatamikia",
                //    //    TransactionBillNumber = "123456123",
                //    //    TransactionDate = 14020216
                //    //});
                //    Console.WriteLine($"lineNumber: {i}");
                //    request.DocString += @$"{i + 1}#100000000#IR270220180205112452320001#14020222#Mohsen Hatamikia#test item#0#+#" + "\n"; //+ "#" + " + "#" + "" + "#" + "" + "#" + "" + "#" + "" + "#" + "12334234" + "\n";
                //}

                var text =  File.ReadAllText("D:\\GroupPaymentFile\\034cf2ea641e4934b6f817d84bf09ff2.txt");


                var watcher = new Stopwatch();
                //var json = JsonConvert.SerializeObject(request);
                //File.WriteAllText($"{Guid.NewGuid():N}.txt", request.DocString);
                watcher.Start();
                var apikey = "11111111-1111-1111-1111-111111111111";
                var url = "http://10.100.8.22:12000/GroupPayment/GroupPaymentRegister";
               // var sourceDeposit = "1.10.409133.2";
                var dataToBeSign = @$"POST#/GroupPayment/GroupPaymentRegister#11111111-1111-1111-1111-111111111111#1.10.409133.2#10#1000000000";
                                    
                string xmlKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>"; 
               //var signature =  utility.SignRequest(dataToBeSign,xmlKey);
               var signature = utility.NewSignReq(dataToBeSign, xmlKey);
              Console.WriteLine($"sign: {Convert.ToBase64String(signature)}");


               // var verifyRes = utility.NewVerifySign(signature,dataToBeSign,xmlKey);   

                var response = utility.SendHttpReq(url, text, apikey);
                //  Console.WriteLine(response);

                watcher.Stop();
                Console.WriteLine($"ElsepsedMil: {watcher.ElapsedMilliseconds}. response: {response}");
                Console.ReadKey();

            }
            catch (Exception ex)
            {

                 throw ex;
            }

            //var configuration = StartUp();
            //RunProgram(configuration);
            //Console.WriteLine("Do you want to Continue?Press Y/N");
            //var answer = Console.ReadLine();
            //if (answer.ToLower() == "y")
            //{
            //    RunProgram(configuration);
            //}
            //else
            //{
            //    Environment.Exit(0);
            //}
        }

       
        public class Request
        {
            public string TrackerId { get; set; }
            public string CustomerNumber { get; set; }
            public string SourceDeposit { get; set; }
            public string RefundDeposit { get; set; }
            public string SourceDepositCommission { get; set; }
            public List<DocumentItem> DocumentItems { get; set; }
            public string DocString { get; set; }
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

        //private static IConfigurationRoot StartUp()
        //{
        //    var configuration = new ConfigurationBuilder()
        //     .SetBasePath(Directory.GetParent(AppContext.BaseDirectory).FullName)
        //     .AddJsonFile("appsettings.json", false)
        //     .Build();

        //    Directory.CreateDirectory(@"D:\Logs\ServiceCaller");
        //    Log.Logger = new LoggerConfiguration()
        //    .WriteTo.File(@"D:\Logs\ServiceCaller\ConsoleLogger.log")
        //    .CreateLogger();

        //    return configuration;
        //}


        //private static void RunProgram(IConfigurationRoot configuration)
        //{
        //    var utility = new Utility();
        //    var apiKey = configuration.GetSection("ApiKey").Value;
        //    var privateKey = configuration.GetSection("PrivateKey").Value;


        //    Console.WriteLine("Please Enter start date:");
        //    var startTime = Console.ReadLine();
        //    Console.WriteLine("Please Enter end date:");
        //    var endTime = Console.ReadLine();

        //    if ((startTime.Contains('/') || endTime.Contains('/')) || (startTime.Length != 8 || endTime.Length != 8))
        //    {
        //        Console.WriteLine("Invalid Date format,Date should have 8 character and not containing / character!");
        //        Log.Information($"Invalid Date format.startTime: {startTime},endTime: {endTime}");
        //    }
        //    else
        //    {
        //        File.WriteAllText(Path.Combine(configuration.GetSection("FilePath").Value, configuration.GetSection("FileName").Value), string.Empty);
        //        var diff = utility.DateDiff(startTime, endTime);
        //        for (int i = 0; i <= diff ; i++)
        //        {
        //            var result = utility.RequestHandler(startTime, apiKey, privateKey, configuration);
        //            if (!result)
        //                break;
        //            startTime = utility.DateAdder(startTime, 1);
        //        }
        //    }
        //}
    }

}
