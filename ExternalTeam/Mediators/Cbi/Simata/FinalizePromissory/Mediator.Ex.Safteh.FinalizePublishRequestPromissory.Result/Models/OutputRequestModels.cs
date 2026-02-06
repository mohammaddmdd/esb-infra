using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result.Models.SubModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Result.Models
{
    public class OutputRequest
    {
        public string TransactionId { get; set; }
        public bool IsAsync { get; set; }

        internal static OutputRequest Set(TransactionModel trxModel)
        {
            if (trxModel == null)
                return null;

            return new OutputRequest()
            {
                TransactionId = trxModel.TransactionId,
                IsAsync = true
            };
        }
    }
}
