namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using TALXIS.TestKit.Selectors.WebClientManagement;

    /// <summary>
    /// The secret key of one-time codes, as users copy it from an authenticator app or a password manager.
    /// </summary>
    [TestClass]
    public class OneTimeCodeKeyTests
    {
        private const string Key = "JBSWY3DPEHPK3PXP";

        [TestMethod]
        public void KeepsAPlainKey()
        {
            Assert.AreEqual(Key, LoginManager.NormalizeOneTimeCodeKey(Key));
        }

        [TestMethod]
        [DataRow("jbswy3dpehpk3pxp")]
        [DataRow("JBSW Y3DP EHPK 3PXP")]
        [DataRow("jbsw-y3dp-ehpk-3pxp")]
        [DataRow("  JBSWY3DPEHPK3PXP\n")]
        public void ReadsAKeyInGroupsOrInLowerCase(string key)
        {
            Assert.AreEqual(Key, LoginManager.NormalizeOneTimeCodeKey(key));
        }

        [TestMethod]
        public void ReadsTheSecretOfAnOtpauthLink()
        {
            Assert.AreEqual(Key, LoginManager.NormalizeOneTimeCodeKey("otpauth://totp/Example:user%40example.test?secret=jbswy3dpehpk3pxp&issuer=Example"));
        }

        [TestMethod]
        public void RefusesAnOtpauthLinkWithoutASecret()
        {
            Assert.ThrowsExactly<ArgumentException>(() => LoginManager.NormalizeOneTimeCodeKey("otpauth://totp/Example:user%40example.test?issuer=Example"));
        }

        [TestMethod]
        public void GeneratesTheSameCodeForEveryFormOfTheKey()
        {
            Assert.AreEqual(LoginManager.GenerateOneTimeCode(Key), LoginManager.GenerateOneTimeCode("jbsw y3dp ehpk 3pxp"));
        }
    }
}
