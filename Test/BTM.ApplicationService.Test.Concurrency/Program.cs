using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Helpers;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace BTM.ApplicationService.Test.Concurrency
{
    class Program
    {
        static void Main(string[] args)
        {
            //while (true)
            //{
            //    Console.WriteLine("Hello World!");
            //    Console.ReadLine();

            //    var thread1Data = new InsertOrUpdateTransaction() { 
            //        TransactionId = "1001-1622031352085-856",
            //        ClientId = 5154,
            //        ModuleApiId = 22325,
            //        RequestId = "972abf98d1ab47b8b8ec1d86d94fa66d",
            //        State = TransactionState.Failed
            //    };

            //    ApiResultSuccess<GetOrInserResultDTO> resul1;
            //    ApiResultSuccess<GetOrInserResultDTO> resul2;
            //    Task.Run(async () => resul1 = await UpdateTransactionAsync(thread1Data));
            //    Task.Run(async () => resul2 = await UpdateTransactionAsync(thread1Data));

                
            //}
           
        }

//        private static async Task<ApiResultSuccess<GetOrInserResultDTO>> UpdateTransactionAsync(InsertOrUpdateTransaction model)
//        {
//            var threadI = new Random().Next(1, 700);
//            try
//            {
//                GetOrInserResultDTO resultModel;
//                var defaultRsCode = 0;
//                var isOriginalTrx = true;

//                var connextionString = "Data Source=10.100.8.22;Initial Catalog=EsbEndVersion;Persist Security Info=True;User ID=appuser;Password=123;MultipleActiveResultSets=True;Max Pool Size=32767;Connection Timeout=120;";
//                using (var context = new TransactionsContext(connextionString))
//                {
//                    var transaction = await context.Transactions.FirstOrDefaultAsync(a => a.TransactionId == model.TransactionId);
//                    if (transaction.State == TransactionState.Reversed || transaction.State == TransactionState.Failed)
//                    {
                       
//                        transaction.State = TransactionState.InProgress;

//                        transaction.ReusedCount++;

//                        if (await context.SaveChangesAsync() > 0)
//                        {
//                            defaultRsCode = 1;
//                            isOriginalTrx = false;
//                        }

//                    }
//                    var persianDate = "1399/06/01";
//                    resultModel = GetOrInserResultDTOExtractor.Extract(persianDate, transaction, defaultRsCode, isOriginalTrx);
//                    var result = await ApiResultSuccess<GetOrInserResultDTO>.Create(resultModel);
//                    return result;
//                }
//            }
//            catch(DbUpdateConcurrencyException e) {
//                Console.WriteLine(threadI);
//                return null;
//            }
//            catch
//            {
//                ;
//                return null;
//            }
//}
    }
}
