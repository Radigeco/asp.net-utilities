using System;
#if NETFRAMEWORK
using System.Web;
#else
using Microsoft.AspNetCore.Http;
#endif

namespace Utilities
{
    /// <summary>
    /// Set of functions which help when dealing with ASP.NET cookies
    /// </summary>
    public static class CookieHelper
    {
#if NETFRAMEWORK
        /// <summary>
        /// Removes given cookie
        /// </summary>
        public static void RemoveCookie(HttpRequestBase request, HttpResponseBase response, string name)
        {
            if (request == null || response == null || string.IsNullOrEmpty(name))
                return;

            if (request.Cookies[name] != null)
            {
                var c = new HttpCookie(name)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                response.Cookies.Add(c);
            }
        }

        /// <summary>
        /// Removes all cookies
        /// </summary>
        public static void RemoveAllCookies(HttpRequestBase request, HttpResponseBase response)
        {
            if (request == null || response == null)
                return;

            foreach (var cookieName in request.Cookies.AllKeys)
            {
                if (string.IsNullOrEmpty(cookieName))
                    continue;

                var cookie = new HttpCookie(cookieName)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                response.Cookies.Add(cookie);
            }
        }
#else
        /// <summary>
        /// Removes given cookie
        /// </summary>
        public static void RemoveCookie(HttpRequest request, HttpResponse response, string name)
        {
            if (request == null || response == null || string.IsNullOrEmpty(name))
                return;

            if (request.Cookies.ContainsKey(name))
            {
                response.Cookies.Delete(name);
            }
        }

        /// <summary>
        /// Removes all cookies
        /// </summary>
        public static void RemoveAllCookies(HttpRequest request, HttpResponse response)
        {
            if (request == null || response == null)
                return;

            foreach (var cookieName in request.Cookies.Keys)
            {
                if (string.IsNullOrEmpty(cookieName))
                    continue;

                response.Cookies.Delete(cookieName);
            }
        }
#endif
    }
}