using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.BranchStatus
{
    public class PichakRequest
    {
        public string sayadId { get; set; }
        public string fromIban { get; set; }
        public string branchUserId1 { get; set; }
        public string branchUserId2 { get; set; }
        public int newStatus { get; set; }
        public string description { get; set; }
    }
}
