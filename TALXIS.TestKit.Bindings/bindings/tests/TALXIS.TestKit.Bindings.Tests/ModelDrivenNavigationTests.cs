namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using OpenQA.Selenium;
    using TALXIS.TestKit.Selectors;

    [TestClass]
    public class ModelDrivenNavigationTests
    {
        private IWebDriver driver = null!;
        private XrmApp xrmApp = null!;

        [TestInitialize]
        public void OpenPage()
        {
            this.driver = PortalTestPage.Open("model-driven-sitemap.html");
            this.xrmApp = new XrmApp(PortalTestPage.Client());
        }

        [TestMethod]
        public void OpensASubAreaOfTheCurrentArea()
        {
            this.xrmApp.Navigation.OpenSubArea("Sales", "Accounts");

            Assert.AreEqual("Sales/Accounts", this.Opened());
        }

        [TestMethod]
        public void OpensTheSubAreaOfTheGivenAreaRatherThanTheOneOfTheCurrentArea()
        {
            this.xrmApp.Navigation.OpenSubArea("Service", "Contacts");

            Assert.AreEqual("Service/Contacts", this.Opened());
        }

        [TestMethod]
        public void FailsWhenTheGivenAreaHasNoSuchSubAreaEvenThoughTheCurrentAreaHas()
        {
            var error = Assert.ThrowsExactly<InvalidOperationException>(() => this.xrmApp.Navigation.OpenSubArea("Service", "Accounts"));

            Assert.AreEqual("No subarea with the name 'Accounts' exists inside of 'Service'.", error.Message);
            Assert.IsNull(this.Opened());
        }

        [TestMethod]
        public void OpensASubAreaOfAnAppWithASingleAreaAndNoAreaSwitcher()
        {
            PortalTestPage.Run("document.querySelector('[data-id=\"sitemap-areaSwitcher-expand-btn\"]').remove();");

            this.xrmApp.Navigation.OpenSubArea("Sales", "Accounts");

            Assert.AreEqual("Sales/Accounts", this.Opened());
        }

        private string? Opened() => this.driver.FindElement(By.TagName("body")).GetAttribute("data-opened");
    }
}
