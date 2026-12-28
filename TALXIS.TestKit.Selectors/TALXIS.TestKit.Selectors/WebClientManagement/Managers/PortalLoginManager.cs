using System;
using System.Linq;
using System.Security;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TALXIS.TestKit.Selectors.Browser;
using TALXIS.TestKit.Selectors.DTO.Locators;

namespace TALXIS.TestKit.Selectors.WebClientManagement
{
    /// <summary>
    /// Signs in to a TALXIS Portal that authenticates through a B2C sign-in page (Azure AD B2C) or a B2B
    /// sign-in page (Microsoft Entra ID): fills in the form, waits for the redirect back to the portal and then for the
    /// portal to finish loading. The model-driven app login (<see cref="LoginManager"/>) does not apply: it expects the
    /// app picker.
    /// </summary>
    public class PortalLoginManager
    {
        private const int SignInAttempts = 2;
        private const int OneTimeCodeAttempts = 3;
        private const string HasUserPrincipalNameScript = "return !!window.TALXIS?.Portal?.User?.getUserPrincipalName?.();";
        private static readonly TimeSpan LoginTimeout = TimeSpan.FromSeconds(60);
        private static readonly TimeSpan SignInTimeout = TimeSpan.FromSeconds(90);

        public PortalLoginManager(WebClient client)
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public WebClient Client { get; }

        /// <param name="identityProvider">
        /// The identity provider the B2C page offers next to its local-account form (its button's id or label) to sign in
        /// with, then on the provider's Microsoft Entra ID pages; null signs in with the page's local-account form.
        /// </param>
        internal BrowserCommandResult<bool> LogIn(Uri portalUrl, SecureString username, SecureString password, SecureString otpToken = null, string identityProvider = null)
        {
            if (username == null || username.Length == 0 || password == null || password.Length == 0)
                throw new ArgumentException("Signing in to a TALXIS Portal needs a username and a password. Set them in user secrets or environment variables.");

            return Client.Execute(Client.GetNoRetryOptions("Portal Login"), driver =>
            {
                for (var attempt = 1; !TrySignIn(driver, portalUrl, username, password, otpToken, identityProvider); attempt++)
                {
                    var shown = PageText(driver);
                    if (attempt == SignInAttempts)
                        throw new WebDriverTimeoutException($"Signing in did not redirect back to {portalUrl.Host}. Check the username and password. The page shows: {shown}");

                    // Azure AD B2C sometimes fails a sign-in with its own error (e.g. "ConnectionTimeOut: An exception has occurred.").
                    Console.WriteLine($"Signing in did not redirect back to {portalUrl.Host} (the page shows: {shown}); signing in again.");
                }

                // The data steps' driver.js depends on the portal's Xrm API.
                return PortalPageManager.WaitForReady(driver, LoginTimeout, "The portal did not finish loading after signing in.");
            });
        }

        // Signs in on the page the portal redirects to and returns whether the browser came back to the portal.
        private static bool TrySignIn(IWebDriver driver, Uri portalUrl, SecureString username, SecureString password, SecureString otpToken, string identityProvider)
        {
            driver.Navigate().GoToUrl(portalUrl);

            // The portal redirects to the sign-in page once its MSAL client has loaded. The B2C page renders its form before
            // its scripts are ready: typing or clicking before then is refused or does not submit the form.
            // A browser that keeps its profile can still be signed in, and the portal then loads without redirecting.
            // With an identity provider, the B2C page counts once its button is ready: the page's local-account email field
            // passes for the B2B one, and B2C pages name their fields differently.
            var hasIdentityProvider = !string.IsNullOrEmpty(identityProvider);
            var wait = new WebDriverWait(driver, LoginTimeout)
            {
                Message = hasIdentityProvider
                    ? $"The B2C sign-in page with the '{identityProvider}' identity provider was not displayed, and the portal did not load signed in."
                    : "Neither the B2C (Azure AD B2C) nor the B2B (Microsoft Entra ID) sign-in page was displayed, and the portal did not load signed in.",
            };
            var signInLinkClicked = false;
            wait.Until(d =>
            {
                if (IsSignedIn(d, portalUrl))
                    return true;

                if (hasIdentityProvider ? IsReady(d, PortalLoginElementsLocators.B2CIdentityProvider(identityProvider)) : IsB2BSignIn(d) || IsB2CSignIn(d))
                    return true;

                // A portal that lists its applications to a visitor starts the sign-in with its "Sign in" link.
                if (!signInLinkClicked && new Uri(d.Url).Host == portalUrl.Host && d.FindElements(PortalLoginElementsLocators.SignInLink).FirstOrDefault(link => link.Displayed) is { } signInLink)
                {
                    signInLink.Click();
                    signInLinkClicked = true;
                }

                return false;
            });

            if (IsSignedIn(driver, portalUrl))
            {
                return true;
            }

            if (hasIdentityProvider)
            {
                ChooseIdentityProvider(driver, identityProvider);
                SignInWithB2B(driver, portalUrl, username, password, otpToken);
            }
            else if (IsB2CSignIn(driver))
            {
                SignInWithB2C(driver, username, password);
            }
            else
            {
                SignInWithB2B(driver, portalUrl, username, password, otpToken);
            }

            try
            {
                new WebDriverWait(driver, LoginTimeout).Until(d => new Uri(d.Url).Host == portalUrl.Host);
                return true;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        // The portal fills in the user principal name of a signed-in user shortly after the page loads and leaves it undefined for a visitor.
        private static bool IsSignedIn(IWebDriver driver, Uri portalUrl)
        {
            return new Uri(driver.Url).Host == portalUrl.Host
                && (bool)((IJavaScriptExecutor)driver).ExecuteScript(HasUserPrincipalNameScript);
        }

        // Any page of the B2B sign-in: a sign-in that starts again can land on a later one than the email.
        private static bool IsB2BSignIn(IWebDriver driver)
        {
            return IsReady(driver, PortalLoginElementsLocators.B2BEmail)
                || IsReady(driver, PortalLoginElementsLocators.B2BPassword)
                || IsReady(driver, PortalLoginElementsLocators.B2BVerificationCodeOption)
                || IsReady(driver, PortalLoginElementsLocators.B2BOneTimeCode);
        }

        private static bool IsB2CSignIn(IWebDriver driver)
        {
            return IsReady(driver, PortalLoginElementsLocators.B2CSignInName)
                && IsReady(driver, PortalLoginElementsLocators.B2CPassword)
                && IsReady(driver, PortalLoginElementsLocators.B2CSignIn);
        }

        // The Azure AD B2C page asks for the username and the password on one form.
        private static void SignInWithB2C(IWebDriver driver, SecureString username, SecureString password)
        {
            driver.FindElement(PortalLoginElementsLocators.B2CSignInName).SendKeys(username.ToUnsecureString());
            driver.FindElement(PortalLoginElementsLocators.B2CPassword).SendKeys(password.ToUnsecureString());
            driver.FindElement(PortalLoginElementsLocators.B2CSignIn).Click();
        }

        // Clicks the identity provider's button on the B2C page and waits for the provider's page: the B2C page's own email
        // field would otherwise pass for the provider's while the browser leaves it.
        private static void ChooseIdentityProvider(IWebDriver driver, string identityProvider)
        {
            var button = PortalLoginElementsLocators.B2CIdentityProvider(identityProvider);
            if (!IsReady(driver, button))
                throw new NoSuchElementException($"The B2C sign-in page does not offer the '{identityProvider}' identity provider. The page shows: {PageText(driver)}");

            var signInHost = new Uri(driver.Url).Host;
            driver.FindElement(button).Click();
            new WebDriverWait(driver, LoginTimeout) { Message = $"Choosing the '{identityProvider}' identity provider did not leave the B2C sign-in page." }
                .Until(d => new Uri(d.Url).Host != signInHost);
        }

        // The B2B pages (Microsoft Entra ID) ask for the email, the password, optionally a one-time code (chosen among the
        // verification methods) and the "stay signed in" prompt, in that order; each is answered when it is shown, until the
        // browser is back on the portal. Each answer is sent once: a page still shown after it is still working on it, and a
        // second code after an accepted one fails the sign-in ("AuthenticationPreviouslyCompleted"). Another code is sent
        // only after Entra ID rejected the previous one.
        private static void SignInWithB2B(IWebDriver driver, Uri portalUrl, SecureString username, SecureString password, SecureString otpToken)
        {
            var deadline = DateTime.UtcNow + SignInTimeout;
            var emailEntered = false;
            var passwordEntered = false;
            var codesEntered = 0;
            var lastCode = string.Empty;

            while (DateTime.UtcNow < deadline && new Uri(driver.Url).Host != portalUrl.Host)
            {
                if (!emailEntered && IsReady(driver, PortalLoginElementsLocators.B2BEmail))
                {
                    OnFreshElement(() => driver.FindElement(PortalLoginElementsLocators.B2BEmail).SendKeys(username.ToUnsecureString() + Keys.Enter));
                    emailEntered = true;
                }
                else if (!passwordEntered && IsReady(driver, PortalLoginElementsLocators.B2BPassword))
                {
                    OnFreshElement(() => driver.FindElement(PortalLoginElementsLocators.B2BPassword).SendKeys(password.ToUnsecureString() + Keys.Enter));
                    passwordEntered = true;
                }
                else if (IsReady(driver, PortalLoginElementsLocators.B2BOneTimeCode) && (codesEntered == 0 || (codesEntered < OneTimeCodeAttempts && IsReady(driver, PortalLoginElementsLocators.B2BOneTimeCodeError))))
                {
                    var key = otpToken?.ToUnsecureString();
                    if (string.IsNullOrWhiteSpace(key))
                    {
                        throw new InvalidOperationException("The sign-in asks for a one-time code, but the user has no 'otptoken' (the secret key of the one-time codes) configured.");
                    }

                    // A code of the time step that was already tried is not tried again: it waits for the next one.
                    var code = LoginManager.GenerateOneTimeCode(key);
                    if (code != lastCode)
                    {
                        OnFreshElement(() =>
                        {
                            var input = driver.FindElement(PortalLoginElementsLocators.B2BOneTimeCode);
                            input.Clear();
                            input.SendKeys(code + Keys.Enter);
                        });
                        lastCode = code;
                        codesEntered++;
                    }
                }
                else if (codesEntered == 0 && IsReady(driver, PortalLoginElementsLocators.B2BVerificationCodeOption))
                {
                    ClickIfStillShown(driver, PortalLoginElementsLocators.B2BVerificationCodeOption);
                }
                // The "stay signed in" button (#idSIButton9) is also the email page's Next and the password page's Sign in:
                // while a page with a field is shown, clicking it would send that page's answer again.
                else if (!IsB2BSignIn(driver) && IsReady(driver, PortalLoginElementsLocators.B2BStaySignedIn))
                {
                    ClickIfStillShown(driver, PortalLoginElementsLocators.B2BStaySignedIn);
                }
                else if (!IsB2BSignIn(driver) && IsReady(driver, PortalLoginElementsLocators.B2BNotNow))
                {
                    ClickIfStillShown(driver, PortalLoginElementsLocators.B2BNotNow);
                }

                Thread.Sleep(500);
            }
        }

        private static string PageText(IWebDriver driver)
        {
            var text = driver.FindElements(By.TagName("body")).FirstOrDefault()?.Text ?? string.Empty;
            return text.Length > 300 ? text.Substring(0, 300) : text;
        }

        // The prompt can go away on its own between seeing it and clicking it, and it can be covered while the page transitions; the sign-in loop tries again.
        private static void ClickIfStillShown(IWebDriver driver, By element)
        {
            try
            {
                driver.FindElement(element).Click();
            }
            catch (Exception e) when (e is NoSuchElementException or StaleElementReferenceException or ElementClickInterceptedException)
            {
            }
        }

        // Runs an action on an element it finds itself, again when the page re-renders between finding and using the element.
        private static void OnFreshElement(Action action)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch (StaleElementReferenceException) when (attempt < 3)
                {
                    Thread.Sleep(300);
                }
            }
        }

        private static bool IsReady(IWebDriver driver, By element)
        {
            try
            {
                return driver.FindElements(element).FirstOrDefault() is { Displayed: true, Enabled: true };
            }
            catch (StaleElementReferenceException)
            {
                // The sign-in page re-rendered between finding the element and reading it: not ready yet.
                return false;
            }
        }
    }
}
