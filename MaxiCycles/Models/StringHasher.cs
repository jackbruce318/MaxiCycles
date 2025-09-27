using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Text;

namespace MaxiCycles.Models
{
    public class StringHasher
    {
        public static string SHA1 (string text)
        {
            var algo = new SHA1Managed ();
            var result = GenerateHashString(algo, text);
            return result;
        }

        public static string SHA256(string text)
        {
            var algo = new SHA256Managed();
            var result = GenerateHashString(algo, text);
            return result;
        }

        public static string SHA384(string text)
        {
            var algo = new SHA384Managed();
            var result = GenerateHashString(algo, text);
            return result;
        }

        public static string SHA512(string text)
        {
            var algo = new SHA512Managed();
            var result = GenerateHashString(algo, text);
            return result;
        }

        public static string MD5(string text)
        {
            var algo = new MD5CryptoServiceProvider();
            var result = GenerateHashString(algo, text);
            return result;
        }

        private static string GenerateHashString(HashAlgorithm algo, string text)
        {
            //compute hash from text parameter
            algo.ComputeHash(Encoding.UTF8.GetBytes(text));

            //get hash value in array of bytes
            var result = algo.Hash;

            //return as hexadecimal string
            return string.Join(string.Empty, result.Select(x => x.ToString("x2")));
        }
    }
}