using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Satna.InquiryCeilingAndFloorSatna.Models
{
    public class ResultDataModel
    {
        public string Ceiling { get; set; }
        public string Floor { get; set; }
        

        public static ResultDataModel Create(SatnaResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Ceiling = responseModel.MaxAmount,
                Floor = responseModel.MinAmount
            };
        }
    }
}
