using System.ComponentModel.DataAnnotations;

namespace InsertConfig.Models
{
    public class Mediator
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string NameSpace { get; set; }
    }
}
