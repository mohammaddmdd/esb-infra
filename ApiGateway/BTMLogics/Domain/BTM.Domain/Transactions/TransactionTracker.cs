using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.Domain.Transactions;

public class TransactionTracker
{
    public long Id { get; set; }
    public string TransactionId { get; set; }
    public string RequesterNodeKey { get; set; }
    public DateTime SenderNodeCreationDateTime { get; set; }
    public string UpdaterNodeKey { get; set; }
    public DateTime UpdaterStartedNodeTime { get; set; }
    public int State { get; set; }
    public DateTime AppInsertDate { get; set; }
    public DateTime DbInsertDate { get; set; }
}
