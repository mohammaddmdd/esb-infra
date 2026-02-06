namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public enum JweAlgorithm
    {
        RSA1_5 = 0,
        RSA_OAEP = 1,
        RSA_OAEP_256 = 2,
        DIR = 3,
        A128KW = 4,
        A192KW = 5,
        A256KW = 6,
        ECDH_ES = 7,
        ECDH_ES_A128KW = 8,
        ECDH_ES_A192KW = 9,
        ECDH_ES_A256KW = 10,
        PBES2_HS256_A128KW = 11,
        PBES2_HS384_A192KW = 12,
        PBES2_HS512_A256KW = 13,
        A128GCMKW = 14,
        A192GCMKW = 15,
        A256GCMKW = 16
    }


}
