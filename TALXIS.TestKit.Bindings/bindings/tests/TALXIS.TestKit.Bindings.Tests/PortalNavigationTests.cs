namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using OpenQA.Selenium;
    using TALXIS.TestKit.Bindings.Extensions;
    using TALXIS.TestKit.Selectors;
    using TALXIS.TestKit.Selectors.WebClientManagement;

    [TestClass]
    public class PortalNavigationTests
    {
        private IWebDriver driver = null!;

        [TestInitialize]
        public void OpenPage() => this.driver = PortalTestPage.Open();

        [TestMethod]
        public void IsReadyOnceThePortalHasLoadedItsNavigationAndPage()
        {
            PortalTestPage.Run("window.TALXIS.Portal.Context = { isNavbarLoaded: true, isLoading: true };");
            Assert.ThrowsExactly<WebDriverTimeoutException>(() => PortalPageManager.WaitForReady(this.driver, TimeSpan.FromSeconds(1), "Not ready."));

            PortalTestPage.Run("window.TALXIS.Portal.Context.isLoading = false;");
            Assert.IsTrue(PortalPageManager.WaitForReady(this.driver, TimeSpan.FromSeconds(1), "Not ready."));
        }

        [TestMethod]
        public void FailsFastWhenThePortalShowsAnError()
        {
            PortalTestPage.Run("document.body.insertAdjacentHTML('beforeend', '<div role=\"dialog\"><i class=\"TALXIS-Portal-errorDialog-title-icon\"></i>Configuration failed</div>');");

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => PortalPageManager.WaitForReady(this.driver, TimeSpan.FromSeconds(5), "Not ready."));
            StringAssert.Contains(error.Message, "Configuration failed");
        }

        [TestMethod]
        public void RefusesToOpenARecordByItsId()
        {
            var navigation = new PortalApp(PortalTestPage.Client()).Navigation;

            Assert.ThrowsExactly<NotSupportedException>(() => navigation.OpenRecord("contact", Guid.NewGuid()));
        }

        [TestMethod]
        public void OpensAnAppFromTheAppSwitcher()
        {
            PortalTestPage.Run("window.TALXIS.Portal.Context = { isNavbarLoaded: true, isLoading: false };");
            PortalTestPage.Run("window.pick = function (title) { clicks.push(title); document.querySelector('.TALXIS__dialog--app-switcher').closest('[role=dialog]').remove(); };");
            PortalTestPage.Run(
                "document.body.insertAdjacentHTML('beforeend', '<div role=\"dialog\"><div class=\"ms-Dialog TALXIS__dialog--app-switcher\">"
                + "<div class=\"ms-DocumentCard\"><div class=\"ms-DocumentCardTitle\" role=\"button\" title=\"Provoz\" onclick=\"pick(this.title)\">Provoz</div></div>"
                + "<div class=\"ms-DocumentCard\"><div class=\"ms-DocumentCardTitle\" role=\"button\" title=\"Adresář\" onclick=\"pick(this.title)\">Adresář</div>"
                + "<div class=\"ms-DocumentCardTitle\" role=\"button\" title=\"Agenda\" onclick=\"pick(this.title)\">Zde naleznete agendu.</div></div>"
                + "</div></div>');");
            new PortalNavigationManager(PortalTestPage.Client()).OpenApp("Adresář");

            Assert.AreEqual("Adresář", PortalTestPage.Clicks());
        }

        [TestMethod]
        [DataRow("Directory", DisplayName = "An area that the bar shows")]
        [DataRow("Inspections", DisplayName = "An area that the bar moved into its overflow menu")]
        public void OpensAnArea(string area)
        {
            PortalTestPage.Run("window.TALXIS.Portal.Context = { isNavbarLoaded: true, isLoading: false };");
            PortalTestPage.Run(
                "document.body.insertAdjacentHTML('beforeend', '<div class=\"TALXIS__command-bar TALXIS__tab-bar\"><div role=\"menubar\">"
                + "<button role=\"menuitem\" title=\"Directory\" onclick=\"clicks.push(this.title)\"><span class=\"ms-Button-label\">Directory</span></button>"
                + "<button role=\"menuitem\" class=\"ms-Button--hasMenu ms-CommandBar-overflowButton\" aria-haspopup=\"true\" onclick=\"showAreaMenu()\">...</button>"
                + "</div></div>');");
            PortalTestPage.Run(
                "window.showAreaMenu = function () { document.body.insertAdjacentHTML('beforeend', '<div class=\"ms-Callout\"><div class=\"ms-ContextualMenu\"><ul role=\"menu\"><li>"
                + "<button role=\"menuitem\" class=\"ms-ContextualMenu-link\" onclick=\"clicks.push(this.innerText)\"><span class=\"ms-ContextualMenu-itemText\">Inspections</span></button>"
                + "</li></ul></div></div>'); };");

            new PortalNavigationManager(PortalTestPage.Client()).OpenArea(area);

            Assert.AreEqual(area, PortalTestPage.Clicks());
        }

        [TestMethod]
        public void FindsAnItemByItsLabelOrSubareaId()
        {
            Assert.IsNotNull(PortalNavigationManager.FindSiteMapItem(this.driver, "Requests"));
            Assert.IsNotNull(PortalNavigationManager.FindSiteMapItem(this.driver, "RequestsSubArea"));
        }

        [TestMethod]
        public void ShowsADisabledItemWithItsMessage()
        {
            var item = PortalNavigationManager.FindSiteMapItem(this.driver, "Deliveries");

            Assert.IsTrue(PortalPageManager.IsDisabled(item));
            Assert.AreEqual("Contact your account manager to get access.", item.GetAttribute("title"));
            Assert.IsFalse(PortalPageManager.IsDisabled(PortalNavigationManager.FindSiteMapItem(this.driver, "Requests")));
        }

        [TestMethod]
        public void FindsNoItemThePortalDoesNotRender()
        {
            Assert.IsNull(PortalNavigationManager.FindSiteMapItem(this.driver, "Administration"));
            Assert.IsTrue(PortalPageManager.StaysAbsent(() => PortalNavigationManager.FindSiteMapItem(this.driver, "Administration") != null));
        }

        [TestMethod]
        public void WaitsForAnItemThatAScriptHidesToBeGone()
        {
            Assert.IsNotNull(PortalNavigationManager.FindSiteMapItem(this.driver, "Settings"), "The item is shown until the page's script hides it.");
            Assert.IsTrue(PortalPageManager.BecomesAbsent(this.driver, () => PortalNavigationManager.FindSiteMapItem(this.driver, "Settings") != null, TimeSpan.FromSeconds(10)));
        }
    }
}
