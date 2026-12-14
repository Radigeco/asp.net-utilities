using System;
using System.Text;

namespace Utilities
{
    /// <summary>
    /// Set of functions which help when dealing with JWT tokens
    /// </summary>
    public static class JwtHelper
    { 
        /// <summary>
        /// Returns the header part of a JWT token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string GetHeader(string token)
        {
            return DecodeSegment(GetSegment(token, 0));
        }

        /// <summary>
        /// Returns the payload part of a JWT token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string GetPayload(string token)
        {
            return DecodeSegment(GetSegment(token, 1));
        }

        /// <summary>
        /// Returns the signature part of a JWT token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string GetSignature(string token)
        {
            return DecodeSegment(GetSegment(token, 2));
        }

        private static string GetSegment(string token, int index)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("JWT token is null or empty.", nameof(token));

            string[] parts = token.Split('.');
            if (parts.Length < 3)
                throw new ArgumentException("Invalid JWT token format.", nameof(token));

            return parts[index];
        }

        /// <summary>
        /// Decodes a given segment of a JWT token
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        private static string DecodeSegment(string segment)
        {
            segment = segment.Replace('-', '+').Replace('_', '/');
            segment = Base64Helper.FixLength(segment);
            byte[] data = Convert.FromBase64String(segment);
            return Encoding.UTF8.GetString(data);
        }
    }

}