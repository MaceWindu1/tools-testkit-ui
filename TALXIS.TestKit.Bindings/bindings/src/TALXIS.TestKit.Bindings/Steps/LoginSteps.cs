namespace TALXIS.TestKit.Bindings.Steps
{
    using System;
    using System.IO;
    using Newtonsoft.Json;
    using OpenQA.Selenium;
    using Reqnroll;
    using TALXIS.TestKit.Selectors;
    using TALXIS.TestKit.Selectors.Browser;
    using System.Collections.Generic;
    using TALXIS.TestKit.Bindings.Configuration;
    using TALXIS.TestKit.Bindings.Extensions;
    using AngleSharp.Dom;
    using System.Threading;
    using OpenQA.Selenium.DevTools;

    /// <summary>
    /// Step bindings related to logging in.
    /// </summary>
    [Binding]
    public class LoginSteps : PowerAppsStepDefiner
    {
        /// <summary>
        /// Logs in to a given app as a given user: the model-driven app of that name, or an app of the TALXIS Portal at the test URL,
        /// as the configured <see cref="TestConfiguration.Target"/> says.
        /// </summary>
        /// <param name="appName">The title of the app, as the app picker shows it in the language of the user, not its unique name.</param>
        /// <param name="userAlias">The alias of the user.</param>
        [Given("I am logged in to the '(.*)' app as '(.*)'")]
        public static void GivenIAmLoggedInToTheAppAs(string appName, string userAlias)
        {
            var user = TestConfig.GetUser(userAlias, useCurrentUser: false);
            var url = TestConfig.ToBrowserUrl(TestConfig.GetTestUrl());
            if (!string.IsNullOrEmpty(user.IdentityProvider))
            {
                IdentityProviderLogin().LogInWithIdentityProvider(url, user.IdentityProvider, user.Username.ToSecureString(), user.Password?.ToSecureString(), user.OtpToken?.ToSecureString(), appName);
                return;
            }

            App.Login.LogIn(url, user.Username.ToSecureString(), user.Password?.ToSecureString(), user.OtpToken?.ToSecureString(), appName);
        }

        /// <summary>
        /// Logs in to the configured target as a given user: the model-driven app that the test URL opens (by its appid),
        /// or the TALXIS Portal at the test URL.
        /// </summary>
        /// <param name="userAlias">The alias of the user.</param>
        [Given(@"I am logged in as '(.*)'")]
        public static void GivenIAmLoggedInAs(string userAlias)
        {
            var user = TestConfig.GetUser(userAlias, useCurrentUser: false);
            if (string.IsNullOrEmpty(user.Username))
            {
                throw new InvalidOperationException($"User '{userAlias}' has no username configured. Set it in user secrets or environment variables.");
            }

            var url = TestConfig.ToBrowserUrl(TestConfig.GetTestUrl());
            if (!string.IsNullOrEmpty(user.IdentityProvider))
            {
                IdentityProviderLogin().LogInWithIdentityProvider(url, user.IdentityProvider, user.Username.ToSecureString(), user.Password?.ToSecureString(), user.OtpToken?.ToSecureString());
                return;
            }

            App.Login.LogIn(url, user.Username.ToSecureString(), user.Password?.ToSecureString(), user.OtpToken?.ToSecureString());
        }

        // Only a TALXIS Portal lists identity providers to choose from; a model-driven app signs in with Entra ID directly.
        private static PortalLogin IdentityProviderLogin()
        {
            return App.Login as PortalLogin
                ?? throw new NotSupportedException("Only a TALXIS Portal signs in through an identity provider. Remove the user's identityProvider setting to sign in to a model-driven app.");
        }
    }
}
