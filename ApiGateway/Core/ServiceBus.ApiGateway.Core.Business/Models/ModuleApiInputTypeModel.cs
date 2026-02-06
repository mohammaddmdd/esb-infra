using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiInputTypeModel
    {

        public byte[] Dll { get; set; }
        public long UpdatedAtTicks { get; set; }


        public static ModuleApiInputTypeModel Set(ModuleApiInputOutputType model)
        {
            if (model == null) return null;

            return new ModuleApiInputTypeModel
            {
                Dll = model.Dll,
                UpdatedAtTicks = model.UpdatedAt.Ticks
            };
        }
    }

}
