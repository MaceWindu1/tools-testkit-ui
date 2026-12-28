using System;
using System.Linq;
using OpenQA.Selenium;
using TALXIS.TestKit.Selectors.Browser;
using TALXIS.TestKit.Selectors.DTO.Locators;

namespace TALXIS.TestKit.Selectors.WebClientManagement
{
    /// <summary>
    /// The navigation (site map) of a TALXIS Portal.
    /// </summary>
    /// <remarks>
    /// The portal renders the sitemap either as a horizontal command bar (items carry <c>data-id="sitemap-entity-{subarea id}"</c>,
    /// a disabled item has <c>aria-disabled</c> and its disabled message as <c>title</c>; hidden items are not rendered) or as a
    /// vertical Fluent navigation.
    /// </remarks>
    public class PortalNavigationManager
    {
        private static readonly TimeSpan NavigationTimeout = TimeSpan.FromSeconds(15);
        private static readonly TimeSpan PageLoadTimeout = TimeSpan.FromSeconds(60);

        // A page that reloads in the background (after the profile of a customer is completed) shows its navigation late.
        private static readonly TimeSpan SubAreaShownTimeout = TimeSpan.FromSeconds(30);

        // How long the switcher that a fresh sign-in shows is awaited before it is opened with the button of the header.
        private static readonly TimeSpan AppSwitcherTimeout = TimeSpan.FromSeconds(10);

        // How long the switcher that the button of the header opens is awaited before the button is clicked again.
        private static readonly TimeSpan LauncherRetryTime = TimeSpan.FromSeconds(8);

        public PortalNavigationManager(WebClient client)
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public WebClient Client { get; }

        /// <summary>
        /// Opens an app by its title from the app switcher dialog that the portal shows after signing in.
        /// </summary>
        internal BrowserCommandResult<bool> OpenApp(string appName)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Open Portal App: {appName}"), driver =>
            {
                try
                {
                    return TryOpenApp(driver, appName);
                }
                catch (NoSuchElementException)
                {
                    // A page can stay loading without showing the app switcher, e.g. when the machine was locked while it
                    // loaded: the page is loaded again, once.
                    driver.Navigate().Refresh();
                    return TryOpenApp(driver, appName);
                }
            });
        }

        private static bool TryOpenApp(IWebDriver driver, string appName)
        {
            var started = DateTime.UtcNow;
            var launcherClickedAt = DateTime.MinValue;
            var clicked = PortalPageManager.WaitFor(
                driver,
                () => AdvanceTowardsApp(driver, appName, started, ref launcherClickedAt),
                PageLoadTimeout);

            if (!clicked)
                throw new NoSuchElementException($"The '{appName}' app is not displayed in the app switcher.");

            // The portal that was open stays in place, and reports itself ready, until the chosen app has replaced it.
            PortalPageManager.WaitUntil(
                driver,
                d => !d.FindElements(PortalAppSwitcherElementsLocators.Tile(appName)).Any(tile => tile.Displayed)
                    && IsNavigationShown(d) ? d : null,
                PageLoadTimeout,
                $"The '{appName}' app did not show its navigation.");
            return PortalPageManager.WaitForReady(driver, PageLoadTimeout, $"The '{appName}' app did not finish loading.");
        }

        private static bool AdvanceTowardsApp(IWebDriver driver, string appName, DateTime started, ref DateTime launcherClickedAt)
        {
            if (IsAppOpen(driver, appName))
                return true;

            var tile = FindDisplayed(driver, PortalAppSwitcherElementsLocators.Tile(appName));
            if (tile != null)
                return TryClick(tile);

            OpenAppSwitcherWhenDue(driver, started, ref launcherClickedAt);
            return false;
        }

        private static bool IsAppOpen(IWebDriver driver, string appName)
        {
            // The title of a page of an app starts with the title of the app: "{app} | {page}".
            return driver.Title.StartsWith($"{appName} | ", StringComparison.Ordinal) && IsNavigationShown(driver);
        }

        private static void OpenAppSwitcherWhenDue(IWebDriver driver, DateTime started, ref DateTime launcherClickedAt)
        {
            // A fresh sign-in shows the app switcher. A browser that is signed in already opens the portal in the app it was
            // in, and the switcher is then opened with the button of the header, which is tried again while no app is shown.
            var launcher = FindDisplayed(driver, PortalAppSwitcherElementsLocators.Launcher);
            if (launcher == null || DateTime.UtcNow - started <= AppSwitcherTimeout || DateTime.UtcNow - launcherClickedAt <= LauncherRetryTime)
                return;

            // The progress overlay of the portal can still cover the button; it is clicked again later.
            if (TryClick(launcher))
                launcherClickedAt = DateTime.UtcNow;
        }

        private static IWebElement FindDisplayed(IWebDriver driver, By locator)
        {
            return driver.FindElements(locator).FirstOrDefault(found => found.Displayed);
        }

        private static bool TryClick(IWebElement element)
        {
            try
            {
                element.Click();
                return true;
            }
            catch (Exception e) when (e is ElementClickInterceptedException || e is ElementNotInteractableException)
            {
                return false;
            }
        }

        private static bool IsNavigationShown(IWebDriver driver)
        {
            return driver.FindElements(PortalNavigationElementsLocators.HorizontalItems)
                .Concat(driver.FindElements(PortalNavigationElementsLocators.VerticalItems))
                .Any(item => item.Displayed);
        }

        internal BrowserCommandResult<bool> OpenPage(string label)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Open Portal Page: {label}"), driver =>
            {
                if (!PortalPageManager.WaitFor(driver, () => FindSiteMapItem(driver, label) is { } item && !PortalPageManager.IsDisabled(item), NavigationTimeout))
                    throw new NoSuchElementException($"The '{label}' subarea is not shown or not enabled.");

                PortalPageManager.ClickWhenUnblocked(driver, () => FindSiteMapItem(driver, label), NavigationTimeout, $"The '{label}' subarea");
                return PortalPageManager.WaitForReady(driver, PageLoadTimeout, $"The '{label}' page did not finish loading.");
            });
        }

        internal BrowserCommandResult<bool> OpenArea(string area)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Open Portal Area: {area}"), driver =>
            {
                PortalPageManager.ClickWhenUnblocked(driver, () => FindArea(driver, area), NavigationTimeout, $"The '{area}' area");
                return PortalPageManager.WaitForReady(driver, PageLoadTimeout, $"The '{area}' area did not finish loading.");
            });
        }

        internal BrowserCommandResult<bool> NavigateToSubArea(string group, string subArea)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Open Portal Page: {subArea} of {group}"), driver =>
            {
                if (!PortalPageManager.WaitFor(driver, () => FindSubAreaOfGroup(driver, group, subArea) is { } item && !PortalPageManager.IsDisabled(item), NavigationTimeout))
                    throw new NoSuchElementException($"The '{subArea}' subarea of the '{group}' group is not shown or not enabled.");

                PortalPageManager.ClickWhenUnblocked(driver, () => FindSubAreaOfGroup(driver, group, subArea), NavigationTimeout, $"The '{subArea}' subarea of the '{group}' group");
                return PortalPageManager.WaitForReady(driver, PageLoadTimeout, $"The '{subArea}' page did not finish loading.");
            });
        }

        internal BrowserCommandResult<bool> IsSubAreaShown(string label, bool shown)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Is Portal Subarea Shown: {label}"), driver => shown
                ? PortalPageManager.WaitFor(driver, () => FindSiteMapItem(driver, label) != null, SubAreaShownTimeout)
                : PortalPageManager.BecomesAbsent(driver, () => FindSiteMapItem(driver, label) != null, NavigationTimeout));
        }

        internal BrowserCommandResult<bool> IsSubAreaDisabled(string label, string message)
        {
            return Client.Execute(Client.GetNoRetryOptions($"Is Portal Subarea Disabled: {label}"), driver =>
                PortalPageManager.WaitFor(
                    driver,
                    () => FindSiteMapItem(driver, label) is { } item && PortalPageManager.IsDisabled(item) && item.GetAttribute("title") == message,
                    NavigationTimeout));
        }

        /// <summary>
        /// Finds an area by its title. The portal shows its areas as the items of the tab bar of the page, apart from the
        /// tabs of a form, which carry a tablist id. The bar keeps a hidden copy of its items to measure them, so only a
        /// displayed item counts. Areas moved into the bar's overflow menu are found by opening it.
        /// </summary>
        /// <returns>The item, or null when it is not displayed.</returns>
        internal static IWebElement FindArea(IWebDriver driver, string area)
        {
            var item = driver.FindElements(PortalNavigationElementsLocators.AreaItems).FirstOrDefault(found => IsArea(found, area));
            if (item != null)
                return item;

            var bars = driver.FindElements(PortalNavigationElementsLocators.AreaBars);
            foreach (var overflow in bars.SelectMany(bar => bar.FindElements(PortalPageElementsLocators.OverflowButton)).Where(button => button.Displayed))
            {
                overflow.Click();
                var menuItem = driver.FindElements(PortalNavigationElementsLocators.MenuArea).FirstOrDefault(found => IsArea(found, area));
                if (menuItem != null)
                    return menuItem;

                PortalPageManager.CloseMenus(driver);
            }

            return null;
        }

        private static bool IsArea(IWebElement item, string area)
        {
            return item.Displayed && (item.GetAttribute("title") == area || PortalPageManager.NormalizeText(item.Text) == area);
        }

        /// <summary>
        /// Finds a navigation item of the vertical navigation by its label in a group. A group is a button that is followed
        /// by the links of its subareas.
        /// </summary>
        /// <returns>The item, or null when it is not displayed.</returns>
        internal static IWebElement FindSubAreaOfGroup(IWebDriver driver, string group, string subArea)
        {
            var inGroup = false;
            foreach (var item in driver.FindElements(PortalNavigationElementsLocators.VerticalItems))
            {
                var text = PortalPageManager.NormalizeText(item.Text);
                if (item.TagName == "button")
                {
                    inGroup = text == group;
                    continue;
                }

                if (inGroup && item.Displayed && text == subArea)
                    return item;
            }

            return null;
        }

        /// <summary>
        /// Finds a navigation item by its label or by its sitemap subarea id.
        /// </summary>
        /// <returns>The item, or null when it is not displayed.</returns>
        internal static IWebElement FindSiteMapItem(IWebDriver driver, string labelOrId)
        {
            var horizontal = driver.FindElements(PortalNavigationElementsLocators.HorizontalItems)
                .FirstOrDefault(item => item.GetAttribute("data-id") == PortalNavigationElementsLocators.ItemIdPrefix + labelOrId
                    || PortalPageManager.NormalizeText(item.Text) == labelOrId);
            if (horizontal != null)
                return horizontal;

            return driver.FindElements(PortalNavigationElementsLocators.VerticalItems)
                .FirstOrDefault(item => item.Displayed && PortalPageManager.NormalizeText(item.Text) == labelOrId);
        }
    }
}
