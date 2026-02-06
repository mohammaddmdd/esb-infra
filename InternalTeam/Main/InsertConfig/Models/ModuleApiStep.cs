using System.ComponentModel.DataAnnotations.Schema;

namespace InsertConfig.Models
{
    public class ModuleApiStep
    {
        public Guid Id { get; set; }
        public string NameSpace { get; set; }
        [Column("ModuleApi_Id")]
        public int ModuleApiId { get; set; }
        [Column("Mediator_Id")]
        public Guid MediatorId { get; set; }
    }
}

