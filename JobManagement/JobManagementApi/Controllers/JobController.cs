using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JobManagementApi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace JobManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        // GET: api/Job
        [HttpGet]
        public string Get()
        {
            using var context = new TransactionsContext();
            var transactions = context.Transactions.ToList();
            return JsonConvert.SerializeObject(transactions);
        }

        // GET: api/Job/5
        [HttpGet("{id}", Name = "Get")]
        public JsonResult Get(string id)
        {
            using var context = new TransactionsContext();
            if (Guid.TryParse(id, out var transactionId))
            {
                var transaction = context.Transactions.SingleOrDefault(t => t.TransactionId == transactionId);
                var ardTransaction = context.ArdTransactions.SingleOrDefault(a => a.TransactionId == transactionId);
                if (transaction != null)
                {
                    var destAccList = ardTransaction.DestinationTransferInfoList.JsonDeserialize<List<DestinationAccountInformation>>();

                    if (string.IsNullOrWhiteSpace(ardTransaction.EscrowAccountNumber))
                    {
                        return new JsonResult(new
                        {
                            Token = transaction.TransactionId,
                            ardTransaction.TransferResult,
                            ardTransaction.SourceAccountNumber,
                            ardTransaction.DocNumber,
                            ardTransaction.TotalAmount,
                            ardTransaction.PaymentId,
                            DestinationTransferInfoList = destAccList
                        })
                        {
                            StatusCode = StatusCodes.Status200OK
                        };
                    }
                    else
                    {
                        return new JsonResult(new
                        {
                            Token = transaction.TransactionId,
                            ardTransaction.TransferResult,
                            ardTransaction.SourceAccountNumber,
                            ardTransaction.EscrowAccountNumber,
                            ardTransaction.DocNumber,
                            ardTransaction.SecondDocNumber,
                            ardTransaction.TotalAmount,
                            ardTransaction.PaymentId,
                            ardTransaction.SecondPaymentId,
                            DestinationTransferInfoList = destAccList
                        })
                        {
                            StatusCode = StatusCodes.Status200OK
                        };
                    }
                }
            }
            return new JsonResult(null)
            {
                StatusCode = StatusCodes.Status404NotFound
            };
        }

        // POST: api/Job
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT: api/Job/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE: api/ApiWithActions/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }


    public class DestinationAccountInformation
    {
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public string Description { get; set; }

    }
}
