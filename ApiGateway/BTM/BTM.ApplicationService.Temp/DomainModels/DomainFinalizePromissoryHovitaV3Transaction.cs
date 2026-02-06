using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.ApplicationService.Temp.DomainModels
{
    public class DomainFinalizePromissoryHovitaV3Transaction
    {
        #region SaftehInput

        public string SaftehRequestId { get; set; }

        public string SignedPdf { get; set; }

        public string UnSignedPdf { get; set; }

        public long? PaymentId { get; set; }

        public string ClientInfo { get; set; }

        #endregion

        public bool IsSuccess { get; set; }

        public string ErrorCode { get; set; }

        public string Message { get; set; }

        #region SaftehResult

        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        #endregion 
        public string EndPointAddress { get; set; }
    }
}
