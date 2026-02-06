using System;
using System.Linq;
using System.Security.Cryptography;

namespace ServiceBus.ApiGateway.Core.Business.TokenCryptography
{
    public static class Base64Url
    {
        public static string Encode(byte[] input)
        {
            var output = Convert.ToBase64String(input);
            output = output.Split('=')[0]; // Remove any trailing '='s
            output = output.Replace('+', '-'); // 62nd char of encoding
            output = output.Replace('/', '_'); // 63rd char of encoding
            return output;
        }

        public static byte[] Decode(string input)
        {
            var output = input;
            output = output.Replace('-', '+'); // 62nd char of encoding
            output = output.Replace('_', '/'); // 63rd char of encoding
            switch (output.Length % 4) // Pad with trailing '='s
            {
                case 0: break; // No pad chars in this case
                case 2: output += "=="; break; // Two pad chars
                case 3: output += "="; break; // One pad char
                default: throw new System.ArgumentOutOfRangeException("input", "Illegal base64url string!");
            }
            var converted = Convert.FromBase64String(output); // Standard base64 decoder
            return converted;
        }
    }
    public class Arrays
    {
        private static RandomNumberGenerator rng;
        internal static RandomNumberGenerator RNG
        {
            get
            {
                return rng ?? (rng = RandomNumberGenerator.Create());
            }
        }
        public static byte[] Random(int sizeBits = 128)
        {
            byte[] data = new byte[sizeBits / 8];

            RNG.GetBytes(data);

            return data;
        }
        public static byte[] Concat(params byte[][] arrays)
        {
            byte[] result = new byte[arrays.Sum(a => (a == null) ? 0 : a.Length)];
            int offset = 0;

            foreach (byte[] array in arrays)
            {
                if (array == null)
                {
                    continue;
                }

                Buffer.BlockCopy(array, 0, result, offset, array.Length);
                offset += array.Length;
            }

            return result;
        }
        public static byte[] FirstHalf(byte[] arr)
        {
            Ensure.Divisible(arr.Length, 2, "Arrays.FirstHalf() expects even number of element in array.");

            int halfIndex = arr.Length / 2;

            byte[] result = new byte[halfIndex];

            Buffer.BlockCopy(arr, 0, result, 0, halfIndex);

            return result;
        }
        public static byte[] SecondHalf(byte[] arr)
        {
            Ensure.Divisible(arr.Length, 2, "Arrays.SecondHalf() expects even number of element in array.");

            int halfIndex = arr.Length / 2;

            byte[] result = new byte[halfIndex];

            Buffer.BlockCopy(arr, halfIndex, result, 0, halfIndex);

            return result;
        }
        public static bool ConstantTimeEquals(byte[] expected, byte[] actual)
        {
            if (expected == actual)
            {
                return true;
            }

            if (expected == null || actual == null)
            {
                return false;
            }

            if (expected.Length != actual.Length)
            {
                return false;
            }

            byte result = 0;
            for (int i = 0; i < expected.Length; i++)
            {
                result |= (byte)(expected[i] ^ actual[i]);
            }

            return result == 0;
        }
        public static byte[] LongToBytes(long value)
        {
            ulong _value = (ulong)value;

            return BitConverter.IsLittleEndian
                ? new[] { (byte)((_value >> 56) & 0xFF), (byte)((_value >> 48) & 0xFF), (byte)((_value >> 40) & 0xFF), (byte)((_value >> 32) & 0xFF), (byte)((_value >> 24) & 0xFF), (byte)((_value >> 16) & 0xFF), (byte)((_value >> 8) & 0xFF), (byte)(_value & 0xFF) }
                : new[] { (byte)(_value & 0xFF), (byte)((_value >> 8) & 0xFF), (byte)((_value >> 16) & 0xFF), (byte)((_value >> 24) & 0xFF), (byte)((_value >> 32) & 0xFF), (byte)((_value >> 40) & 0xFF), (byte)((_value >> 48) & 0xFF), (byte)((_value >> 56) & 0xFF) };
        }
    }
    public class Ensure
    {

        public static T Type<T>(object obj, string msg, params object[] args)
        {
            if (!(obj is T))
            {
                throw new ArgumentException(msg);
            }

            return (T)obj;
        }


        public static void BitSize(byte[] array, long expectedSize, string msg, params object[] args)
        {
            if (expectedSize != array.Length * 8L)
            {
                throw new ArgumentException(string.Format(msg, args));
            }
        }


        public static void Divisible(int arg, int divisor, string msg, params object[] args)
        {
            if (arg % divisor != 0)
            {
                throw new ArgumentException(string.Format(msg, args));
            }
        }

    }

}
