using Mediator.Edgham.TosanValidatePin.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Edgham.Tosan.PinValidation.ValidatePin.Builders.RequestModelBuilder
{
    public abstract class BaseModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                EncryptedPan = "5EAC376DA265921E08BB01264BCB9F9F",
                PinblockInfo = new PinblockInfo
                {
                    EncryptedPinBlock = "D7A3985DD90AC3E4",
                    PinBlockSize = 64,
                    PinBlockFormat = "FORMAT_ZERO",
                    CipherPadding = "NoPadding",
                    CipherMode = "ECB",
                    CipherAlgorithm = "DESede"
                },
                PinOffset = "947800000000",
                CardCIIN = "505785",
                CardCRNO = "600"
            };
        }
    }
}
