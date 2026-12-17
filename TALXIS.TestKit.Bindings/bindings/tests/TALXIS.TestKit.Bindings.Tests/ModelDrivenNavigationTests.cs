namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using System.Diagnostics;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using OpenQA.Selenium;
    using TALXIS.TestKit.Selectors;

    [TestClass]
    public class ModelDrivenNavigationTests
    {
        // A command that is retried waits this long before its next attempt.
        private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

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

        [TestMethod]
        public void OpensAnArea()
        {
            this.xrmApp.Navigation.OpenArea("Service");

            Assert.AreEqual(1, this.driver.FindElements(By.CssSelector("[data-id='sitemap-entity-Cases']")).Count);
        }

        [TestMethod]
        public void FailsAtOnceWhenTheAreaToOpenDoesNotExist()
        {
            var watch = Stopwatch.StartNew();

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => this.xrmApp.Navigation.OpenArea("Marketing"));

            Assert.AreEqual("No area with the name 'Marketing' exists.", error.Message);
            Assert.IsTrue(watch.Elapsed < RetryDelay, $"It took {watch.Elapsed} to fail.");
        }

        [TestMethod]
        public void FailsAtOnceWhenTheAreaOfTheSubAreaDoesNotExist()
        {
            var watch = Stopwatch.StartNew();

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => this.xrmApp.Navigation.OpenSubArea("Marketing", "Accounts"));

            Assert.AreEqual("No area with the name 'Marketing' exists.", error.Message);
            Assert.IsNull(this.Opened());
            Assert.IsTrue(watch.Elapsed < RetryDelay, $"It took {watch.Elapsed} to fail.");
        }

        private string? Opened() => this.driver.FindElement(By.TagName("body")).GetAttribute("data-opened");
    }
}
