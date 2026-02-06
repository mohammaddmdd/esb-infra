using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.ChequeBlock
{
    public class PichakRequestModel
    {
        public string sayadId { get; set; }

        public string requestDate { get; set; }

        public string reasonCode { get; set; }

        public string letterNumber { get; set; }

       public string letterDate { get; set; }

        public PichakBlocker blocker { get; set; }

        public PichakBlockerAgent blockerAgent { get; set; }        
    }

    #region PichakBlocker

    public abstract class PichakBlockerBase
    {
        public string shahabId { get; set; }

        public string idCode { get; set; }

        public int idType { get; set; }
    }

    public class PichakBlocker : PichakBlockerBase
    {

    }

    public class PichakBlockerAgent : PichakBlockerBase
    {

    }

    #endregion
}
