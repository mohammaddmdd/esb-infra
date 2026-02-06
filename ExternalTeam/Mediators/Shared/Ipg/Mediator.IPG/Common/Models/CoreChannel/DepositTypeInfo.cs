using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fanap.IPG.Common.Models.CoreChannel
{
    public   class DepositTypeInfo
    {
        public string Number { get; set; }

        public string Title { get; set; }

        public byte DepositTypeKind { get; set; }

        public bool WithdrawRight { get; set; }

        public bool DepositRight { get; set; }
    }
}
