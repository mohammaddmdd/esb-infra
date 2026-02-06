using System;
using System.ComponentModel.DataAnnotations;

namespace BTM.Domain.HearBeats
{
    public class HeartBeat
    {
        [Key]
        public int Id { get; set; }
        public DateTime? LastHearBeat { get; set; }
        public string NodeId { get; set; }
        [ConcurrencyCheck]
        public byte[] RowVersion { get; set; }
    }
}
