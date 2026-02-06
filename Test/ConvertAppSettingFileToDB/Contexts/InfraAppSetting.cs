using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertAppSettingFileToDB.Contexts
{
    public class InfraAppSetting
    {
        public InfraAppSetting()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            //InfraAppSettingValues = new List<InfraAppSettingValue>();
        }

        public Guid Id { get; set; }
        public string Path { get; set; }
        public string Description { get; set; }
        public bool IsEncrypted { get; set; }
        public string Default_Value { get; set; }
        public string App_Name { get; set; }
        public long Using_Version { get; set; }
        public DateTime? InsertDate { get; set; }
        //public virtual List<InfraAppSettingValue> InfraAppSettingValues { get; set; }

    }
}
