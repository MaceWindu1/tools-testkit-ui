namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Newtonsoft.Json;
    using TALXIS.TestKit.Selectors.WebClientManagement.Helpers;

    [TestClass]
    public class CookieManagerTests
    {
        private const string SignInDomain = ".login.microsoftonline.com";

        [TestMethod]
        public void SkipsAnExpiredShortLivedCookieAndKeepsTheSignIn()
        {
            var user = SaveCookies(
                Cookie("ESTSAUTH", null),
                Cookie("ESTSAUTHPERSISTENT", DateTime.Now.AddMonths(3)),
                Cookie("esctx-expired", DateTime.Now.AddMinutes(-30)),
                Cookie("esctx-valid", DateTime.Now.AddMinutes(30)));

            Assert.IsTrue(CookieManager.TryLoadCookies(null, user));
            CollectionAssert.AreEquivalent(
                new[] { "ESTSAUTH", "ESTSAUTHPERSISTENT", "esctx-valid" },
                CookieManager.UserLoginCookies[user].Select(cookie => cookie.Name).ToArray());
            Assert.IsTrue(File.Exists(CookieFile(user)));
        }

        [TestMethod]
        public void DropsTheSavedSignInWhenItsSignInCookieHasExpired()
        {
            var user = SaveCookies(
                Cookie("ESTSAUTH", null),
                Cookie("ESTSAUTHPERSISTENT", DateTime.Now.AddMinutes(-1)),
                Cookie("esctx-valid", DateTime.Now.AddMinutes(30)));

            Assert.IsFalse(CookieManager.TryLoadCookies(null, user));
            Assert.IsFalse(CookieManager.UserLoginCookies.ContainsKey(user));
            Assert.IsFalse(File.Exists(CookieFile(user)));
        }

        [TestMethod]
        public void DropsASignInWithoutStaySignedInWhenAnyCookieHasExpired()
        {
            var user = SaveCookies(
                Cookie("ESTSAUTH", null),
                Cookie("esctx-expired", DateTime.Now.AddMinutes(-30)));

            Assert.IsFalse(CookieManager.TryLoadCookies(null, user));
            Assert.IsFalse(File.Exists(CookieFile(user)));
        }

        [TestMethod]
        public void KeepsASignInWithoutStaySignedInWhileNoCookieHasExpired()
        {
            var user = SaveCookies(
                Cookie("ESTSAUTH", null),
                Cookie("esctx-valid", DateTime.Now.AddMinutes(30)));

            Assert.IsTrue(CookieManager.TryLoadCookies(null, user));
            Assert.IsTrue(File.Exists(CookieFile(user)));
        }

        [TestMethod]
        public void DropsSavedCookiesWithoutASignInCookie()
        {
            var user = SaveCookies(Cookie("esctx-valid", DateTime.Now.AddMinutes(30)));

            Assert.IsFalse(CookieManager.TryLoadCookies(null, user));
            Assert.IsFalse(File.Exists(CookieFile(user)));
        }

        private static string SaveCookies(params SerializableCookie[] cookies)
        {
            var user = $"{Guid.NewGuid():N}@example.com";
            File.WriteAllText(CookieFile(user), JsonConvert.SerializeObject(cookies));
            return user;
        }

        private static string CookieFile(string user) => $"cookies_{user}.json";

        private static SerializableCookie Cookie(string name, DateTime? expiry) => new SerializableCookie
        {
            Name = name,
            Value = "value",
            Domain = SignInDomain,
            Path = "/",
            Expiry = expiry,
        };
    }
}
