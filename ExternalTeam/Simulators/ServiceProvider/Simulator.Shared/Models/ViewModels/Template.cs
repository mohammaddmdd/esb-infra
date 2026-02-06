using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.Shared.Models.ViewModels
{
    public class TemplateViewModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            public string Name { get; set; }
            public string Content { get; set; }
            public long UserId { get; set; }
            public int AreaId { get; set; }
        }

        public class Index : Base
        {
            //public TemplateKind Kind { get; set; }
            public string Kind { get; set; }
        }

        public class UpSert : Index
        {
            public Template ToDb()
            {
                return new Template()
                {
                    Id = Id,
                    Name = Name,
                    Content = Content,
                    Kind = Kind,
                    UserId = UserId,
                    AreaId = AreaId,
                };
            }
        }
    }
}
