using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssueChequeEnd.Models
{
    public class RequestModel
    {
        public string BankCode { get; set; }
        public string IdentificationNumber { get; set; }
        public IList<Item> Receivers { get; set; }
        public IList<string> IdentificationNumbersigners { get; set; }
        public string SayadId { get; set; }
        public string SerialNo { get; set; }
        public string SeriesNo { get; set; }
        public long Amount { get; set; }
        public string DueDate { get; set; }
        public string Description { get; set; }
        public string ToIban { get; set; }
        public string Reason { get; set; }
    }

    public class Item
    {
        public string Name { get; set; }
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
    }
}
