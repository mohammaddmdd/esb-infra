using Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationInquiryProfile.Models
{
    public class InputRequest
    {
        public long? Offset { get; set; }

        public long? Size { get; set; }

        public string PrimaryId { get; set; }

        public string PrimaryIdType { get; set; }

        public bool? Owner { get; set; }

        internal void Validate(long maxSize)
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Offset == null && Size == null && string.IsNullOrWhiteSpace(PrimaryId) && string.IsNullOrWhiteSpace(PrimaryIdType) && Owner == null)
            {
                errorList.Add(new ErrorItemWithValue { Code = 3553, ParamName = ConstVariables.RequestEsbPropOffset, ParamPath = ConstVariables.RequestEsbPropOffset, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 3553, ParamName = ConstVariables.RequestEsbPropSize, ParamPath = ConstVariables.RequestEsbPropSize, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 3553, ParamName = ConstVariables.RequestEsbPropPrimaryId, ParamPath = ConstVariables.RequestEsbPropPrimaryId, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 3553, ParamName = ConstVariables.RequestEsbPropPrimaryIdType, ParamPath = ConstVariables.RequestEsbPropPrimaryIdType, Values = null });
                errorList.Add(new ErrorItemWithValue { Code = 3553, ParamName = ConstVariables.RequestEsbPropOwner, ParamPath = ConstVariables.RequestEsbPropOwner, Values = null });
            }
            if (errorList.Any())
                throw new MediatorException("AllInputRequestPropertiesAreNullOrEmpty", 1038, errorList);

            if (Size != null && Size > maxSize)
                errorList.Add(new ErrorItemWithValue { Code = 1194, ParamName = ConstVariables.RequestEsbPropSize, ParamPath = ConstVariables.RequestPropertySize, Values = null });

            if (errorList.Any())
                throw new MediatorException("InvalidSize", 1038, errorList);
        }
    }
}
