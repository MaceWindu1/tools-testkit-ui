using System;
using System.IO;
using Newtonsoft.Json;
using OpenQA.Selenium;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Concurrent;

namespace TALXIS.TestKit.Selectors.WebClientManagement.Helpers
{
    internal static class CookieManager
    {
        internal static readonly ConcurrentDictionary<string, IEnumerable<Cookie>> UserLoginCookies;

        private const string CookieFilePath = "cookies";
        private const string LoginUrl = "https://login.microsoftonline.com/";
        private const string FakeLoginUrl = "https://login.microsoftonline.com/fake/login";

        // The cookies that hold the sign-in session; the others cannot sign in without one of them.
        private static readonly HashSet<string> SessionCookieNames = new HashSet<string> { "ESTSAUTH", "ESTSAUTHPERSISTENT" };

        static CookieManager()
        {
            UserLoginCookies = new ConcurrentDictionary<string, IEnumerable<Cookie>>();
        }

        internal static void LoginViaCookies(IWebDriver driver, Uri orgUrl, string username)
        {
            driver.Navigate().GoToUrl(FakeLoginUrl);

            foreach (var cookie in UserLoginCookies[username])
            {
                driver.Manage().Cookies.AddCookie(cookie);
            }

            driver.Navigate().GoToUrl(orgUrl);
        }

        internal static void SaveCookies(IWebDriver driver, Uri returnUrl, string userName)
        {
            driver.Navigate().GoToUrl(LoginUrl);
            var cookies = driver.Manage().Cookies.AllCookies;
            driver.Navigate().GoToUrl(returnUrl);

            var requiredCookieNames = new HashSet<string>
            {
                "ESTSAUTH",
                "ESTSAUTHPERSISTENT",
                "buid",
                "esctx" 
            };

            var filteredCookies = cookies
                .Where(cookie => requiredCookieNames.Contains(cookie.Name) || cookie.Name.StartsWith("esctx-"))
                .ToList();

            UserLoginCookies.TryAdd(userName, filteredCookies);

            var userCookieFilePath = $"{CookieFilePath}_{userName}.json";

            File.WriteAllText(
                userCookieFilePath,
                JsonConvert.SerializeObject(filteredCookies.Select(cookie => new SerializableCookie(cookie))));
        }

        internal static bool TryLoadCookies(IWebDriver driver, string userName)
        {
            var userCookieFilePath = $"{CookieFilePath}_{userName}.json";

            if (!File.Exists(userCookieFilePath))
            {
                return false;
            }

            try
            {
                var currentDateTime = DateTime.Now;

                var cookies = JsonConvert.DeserializeObject<List<SerializableCookie>>(File.ReadAllText(userCookieFilePath));

                // The short-lived esctx-* cookies expire within the hour while the sign-in cookies last months: skip
                // the expired ones, and give up only when a sign-in cookie has expired or none was saved.
                var validCookies = cookies
                    .Where(cookie => cookie.Expiry is null || cookie.Expiry >= currentDateTime)
                    .ToList();
                var sessionCookies = cookies.Where(cookie => SessionCookieNames.Contains(cookie.Name)).ToList();

                if (sessionCookies.Count == 0 || sessionCookies.Any(cookie => !validCookies.Contains(cookie)))
                {
                    UserLoginCookies.TryRemove(userName, out _);

                    File.Delete(userCookieFilePath);

                    return false;
                }

                UserLoginCookies.TryAdd(userName, validCookies
                    .Select(cookie => new Cookie(cookie.Name, cookie.Value, cookie.Domain, cookie.Path, cookie.Expiry))
                    .ToList());

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
