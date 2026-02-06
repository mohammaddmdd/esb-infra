using Mediator.In.Cms.ChangePinByUser.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Cms.ChangePinByUser
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyCardNumber(),
                   AddEmptyPinType(),
                   AddEmptyOldPin(),
                   AddEmptyNewPin(),
                   AddNonNumericPinType(),
                };
                return data;
            }
        }

        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
                };
                return data;
            }
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                CardNumber = "5022291000007417",
                PinType = "1",
                OldPin = "5d373524feebe80880c1fbc9c2a95f5078e0855bd12cfc9a248f60199f1c8d13b65004b5c1fe29da8f1a23fb63a54cc12eea192572e72ca1143d4dd2f5dcbdbae9b21b5b3df610b621effa7929ddb6ef7f948558195f3926c7e1a72f0198bb3bce5e3dc67abd621e54d14f082aa5eb809eefd38ae6fe1efdecde8c1afbd19b00f7d9b95e748017f0280a6cd4d2e30fbf7291c37f1b902d14ffbf8576413e377065c4d67f54504f6466493e44ec70942f18616c2fc6c288c3906b5d739076d864ba32ea217b4615a0277fc52d748ded4599b2ae63f5224e6584e34cb04092f9452d3a763c740783dcff43c03e59719aebf823dfc96e831f4a39b5e14065542175",
                NewPin = "8b00eda3c0a8ad4b01381d736a0bdd947a14b16ce33b0912e2aa9c80c868bd0a1fb2094c57aa403142ee0dc72e9cd007d6afad32f1f9592ee082783e63aa44e1af5d4eb0168b9e5e3727e22a303b4afabf75bb92a06b7fe0efddb42921b70f6015b92ad6aabab07315ae55577709543e2dee450c4da21e91a89dd65306a24a56dea8344cbe2f7e42d8a5e0596ad83c5e8907cd1db8fb55e81fc8760f2a0d2f9d350840b103f22b3e1dca7b64adea469c94425097bfbff638d441219d40229ced4f63641808e033d59fabd0ddb3980fffc789e4c80bb181ba621de7da36140376d6f06185b777b95849f11f61222c481833edf9a69c3d92996a2f9f8c89a9c882"
            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }

        private static RequestModel AddEmptyCardNumber()
        {
            return new RequestModel
            {
                CardNumber = "",
                PinType = "1",
                OldPin = "5d373524feebe80880c1fbc9c2a95f5078e0855bd12cfc9a248f60199f1c8d13b65004b5c1fe29da8f1a23fb63a54cc12eea192572e72ca1143d4dd2f5dcbdbae9b21b5b3df610b621effa7929ddb6ef7f948558195f3926c7e1a72f0198bb3bce5e3dc67abd621e54d14f082aa5eb809eefd38ae6fe1efdecde8c1afbd19b00f7d9b95e748017f0280a6cd4d2e30fbf7291c37f1b902d14ffbf8576413e377065c4d67f54504f6466493e44ec70942f18616c2fc6c288c3906b5d739076d864ba32ea217b4615a0277fc52d748ded4599b2ae63f5224e6584e34cb04092f9452d3a763c740783dcff43c03e59719aebf823dfc96e831f4a39b5e14065542175",
                NewPin = "8b00eda3c0a8ad4b01381d736a0bdd947a14b16ce33b0912e2aa9c80c868bd0a1fb2094c57aa403142ee0dc72e9cd007d6afad32f1f9592ee082783e63aa44e1af5d4eb0168b9e5e3727e22a303b4afabf75bb92a06b7fe0efddb42921b70f6015b92ad6aabab07315ae55577709543e2dee450c4da21e91a89dd65306a24a56dea8344cbe2f7e42d8a5e0596ad83c5e8907cd1db8fb55e81fc8760f2a0d2f9d350840b103f22b3e1dca7b64adea469c94425097bfbff638d441219d40229ced4f63641808e033d59fabd0ddb3980fffc789e4c80bb181ba621de7da36140376d6f06185b777b95849f11f61222c481833edf9a69c3d92996a2f9f8c89a9c882"
            };
        }
        private static RequestModel AddEmptyPinType()
        {
            return new RequestModel
            {
                CardNumber = "5022291000007417",
                OldPin = "5d373524feebe80880c1fbc9c2a95f5078e0855bd12cfc9a248f60199f1c8d13b65004b5c1fe29da8f1a23fb63a54cc12eea192572e72ca1143d4dd2f5dcbdbae9b21b5b3df610b621effa7929ddb6ef7f948558195f3926c7e1a72f0198bb3bce5e3dc67abd621e54d14f082aa5eb809eefd38ae6fe1efdecde8c1afbd19b00f7d9b95e748017f0280a6cd4d2e30fbf7291c37f1b902d14ffbf8576413e377065c4d67f54504f6466493e44ec70942f18616c2fc6c288c3906b5d739076d864ba32ea217b4615a0277fc52d748ded4599b2ae63f5224e6584e34cb04092f9452d3a763c740783dcff43c03e59719aebf823dfc96e831f4a39b5e14065542175",
                NewPin = "8b00eda3c0a8ad4b01381d736a0bdd947a14b16ce33b0912e2aa9c80c868bd0a1fb2094c57aa403142ee0dc72e9cd007d6afad32f1f9592ee082783e63aa44e1af5d4eb0168b9e5e3727e22a303b4afabf75bb92a06b7fe0efddb42921b70f6015b92ad6aabab07315ae55577709543e2dee450c4da21e91a89dd65306a24a56dea8344cbe2f7e42d8a5e0596ad83c5e8907cd1db8fb55e81fc8760f2a0d2f9d350840b103f22b3e1dca7b64adea469c94425097bfbff638d441219d40229ced4f63641808e033d59fabd0ddb3980fffc789e4c80bb181ba621de7da36140376d6f06185b777b95849f11f61222c481833edf9a69c3d92996a2f9f8c89a9c882"
            };
        }

        private static RequestModel AddEmptyOldPin()
        {
            return new RequestModel
            {
                CardNumber = "5022291000007417",
                PinType = "1",
                NewPin = "8b00eda3c0a8ad4b01381d736a0bdd947a14b16ce33b0912e2aa9c80c868bd0a1fb2094c57aa403142ee0dc72e9cd007d6afad32f1f9592ee082783e63aa44e1af5d4eb0168b9e5e3727e22a303b4afabf75bb92a06b7fe0efddb42921b70f6015b92ad6aabab07315ae55577709543e2dee450c4da21e91a89dd65306a24a56dea8344cbe2f7e42d8a5e0596ad83c5e8907cd1db8fb55e81fc8760f2a0d2f9d350840b103f22b3e1dca7b64adea469c94425097bfbff638d441219d40229ced4f63641808e033d59fabd0ddb3980fffc789e4c80bb181ba621de7da36140376d6f06185b777b95849f11f61222c481833edf9a69c3d92996a2f9f8c89a9c882"
            };
        }

        private static RequestModel AddEmptyNewPin()
        {
            return new RequestModel
            {
                CardNumber = "5022291000007417",
                PinType = "1",
                OldPin = "5d373524feebe80880c1fbc9c2a95f5078e0855bd12cfc9a248f60199f1c8d13b65004b5c1fe29da8f1a23fb63a54cc12eea192572e72ca1143d4dd2f5dcbdbae9b21b5b3df610b621effa7929ddb6ef7f948558195f3926c7e1a72f0198bb3bce5e3dc67abd621e54d14f082aa5eb809eefd38ae6fe1efdecde8c1afbd19b00f7d9b95e748017f0280a6cd4d2e30fbf7291c37f1b902d14ffbf8576413e377065c4d67f54504f6466493e44ec70942f18616c2fc6c288c3906b5d739076d864ba32ea217b4615a0277fc52d748ded4599b2ae63f5224e6584e34cb04092f9452d3a763c740783dcff43c03e59719aebf823dfc96e831f4a39b5e14065542175"
            };
        }

        private static RequestModel AddNonNumericPinType()
        {
            return new RequestModel
            {
                CardNumber = "5022291000007417",
                PinType = "a",
                OldPin = "5d373524feebe80880c1fbc9c2a95f5078e0855bd12cfc9a248f60199f1c8d13b65004b5c1fe29da8f1a23fb63a54cc12eea192572e72ca1143d4dd2f5dcbdbae9b21b5b3df610b621effa7929ddb6ef7f948558195f3926c7e1a72f0198bb3bce5e3dc67abd621e54d14f082aa5eb809eefd38ae6fe1efdecde8c1afbd19b00f7d9b95e748017f0280a6cd4d2e30fbf7291c37f1b902d14ffbf8576413e377065c4d67f54504f6466493e44ec70942f18616c2fc6c288c3906b5d739076d864ba32ea217b4615a0277fc52d748ded4599b2ae63f5224e6584e34cb04092f9452d3a763c740783dcff43c03e59719aebf823dfc96e831f4a39b5e14065542175",
                NewPin = "8b00eda3c0a8ad4b01381d736a0bdd947a14b16ce33b0912e2aa9c80c868bd0a1fb2094c57aa403142ee0dc72e9cd007d6afad32f1f9592ee082783e63aa44e1af5d4eb0168b9e5e3727e22a303b4afabf75bb92a06b7fe0efddb42921b70f6015b92ad6aabab07315ae55577709543e2dee450c4da21e91a89dd65306a24a56dea8344cbe2f7e42d8a5e0596ad83c5e8907cd1db8fb55e81fc8760f2a0d2f9d350840b103f22b3e1dca7b64adea469c94425097bfbff638d441219d40229ced4f63641808e033d59fabd0ddb3980fffc789e4c80bb181ba621de7da36140376d6f06185b777b95849f11f61222c481833edf9a69c3d92996a2f9f8c89a9c882"
            };
        }
    }
}
