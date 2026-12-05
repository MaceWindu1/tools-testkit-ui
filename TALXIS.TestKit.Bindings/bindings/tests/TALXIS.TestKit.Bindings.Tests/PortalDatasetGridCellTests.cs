namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using OpenQA.Selenium;
    using TALXIS.TestKit.Selectors;
    using TALXIS.TestKit.Selectors.WebClientManagement;

    /// <summary>
    /// The cells of a field-bound dataset grid (the base-controls grid of a VirtualDataset control): found by their row's name
    /// and their column's header, in the grid of the dialog when one is shown; switches, number cells and their values.
    /// </summary>
    [TestClass]
    public class PortalDatasetGridCellTests
    {
        private IWebDriver driver = null!;
        private IDatasetGrid grid = null!;

        [TestInitialize]
        public void OpenPage()
        {
            this.driver = PortalTestPage.Open();
            this.grid = new PortalApp(PortalTestPage.Client()).DatasetGrid;
        }

        [TestMethod]
        public void FindsACellByItsRowNameAndColumnHeader()
        {
            PortalTestPage.Run("showPageGrid()");

            Assert.AreEqual("901", Text(PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price")));
            Assert.AreEqual("902", Text(PortalGridManager.FindDatasetCell(this.driver, "Apple juice", "Unit price")), "A row whose name only starts with another row's name is a row of its own.");
            Assert.IsNull(PortalGridManager.FindDatasetCell(this.driver, "Plum", "Unit price"));
            Assert.IsNull(PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit cost"));
        }

        [TestMethod]
        public void FindsTheCellInTheGridOfTheDialogRatherThanOnThePageBehindIt()
        {
            PortalTestPage.Run("showPageGrid(); showGridDialog()");

            Assert.AreEqual("1 200", Text(PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price")));
        }

        [TestMethod]
        public void FindsAColumnByTheTitleOfItsHeaderOrByItsTextWithoutTheRequiredMarker()
        {
            PortalTestPage.Run("showGridDialog()");

            Assert.IsNotNull(PortalGridManager.FindDatasetCell(this.driver, "Apple", "In stock"), "The header's text is 'In stock*'.");
            Assert.IsNotNull(PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price"), "The title of an aggregated column's header is 'Unit price (Sum)'.");
            Assert.IsNotNull(PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price (Sum)"));
        }

        [TestMethod]
        public void FindsARowWhoseNameCellAlsoShowsAHint()
        {
            PortalTestPage.Run("showGridDialog()");

            Assert.AreEqual("---", Text(PortalGridManager.FindDatasetCell(this.driver, "Pear", "Unit price")));
        }

        [TestMethod]
        public void TakesTheGridThatHasTheRowWhenSeveralHaveTheColumn()
        {
            PortalTestPage.Run("showGridDialog('two-grids')");

            Assert.AreEqual("450", Text(PortalGridManager.FindDatasetCell(this.driver, "Cherry", "Unit price")));
        }

        [TestMethod]
        public void RefusesARowThatSeveralGridsHave()
        {
            PortalTestPage.Run("showGridDialog('same-row-in-two-grids')");

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price"));
            StringAssert.Contains(error.Message, "More than one grid shows the 'Unit price' column and the 'Apple' row.");
        }

        [TestMethod]
        public void RefusesARowNameThatTheGridShowsTwice()
        {
            PortalTestPage.Run("showGridDialog('duplicate-row')");

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => PortalGridManager.FindDatasetCell(this.driver, "Apple", "Unit price"));
            StringAssert.Contains(error.Message, "More than one row of the grid shows 'Apple'.");
        }

        [TestMethod]
        public void ScrollsToAColumnWhoseCellsAreNotRendered()
        {
            PortalTestPage.Run("showGridDialog()");
            Assert.AreEqual(0, this.driver.FindElements(By.CssSelector(".ms-Dialog .ag-cell[col-id='sample_note']")).Count, "The column is out of view.");

            Assert.IsTrue(this.grid.HasCellValue("Apple", "Note", "Delivered weekly", out var actual), $"The cell shows '{actual}'.");
        }

        [TestMethod]
        public void TurnsASwitchOnAndWaitsUntilItShowsTheState()
        {
            PortalTestPage.Run("showGridDialog()");

            this.grid.SetSwitch("Apple", "In stock", on: true);

            Assert.AreEqual("true", Switch("Apple").GetAttribute("aria-checked"));
            Assert.IsTrue(this.grid.IsSwitchOn("Apple", "In stock", on: true));
        }

        [TestMethod]
        public void LeavesASwitchThatAlreadyShowsTheStateAlone()
        {
            PortalTestPage.Run("showGridDialog()");

            this.grid.SetSwitch("Apple juice", "In stock", on: true);

            Assert.AreEqual(string.Empty, PortalTestPage.Clicks(), "The switch was clicked.");
        }

        [TestMethod]
        public void RefusesToTurnAReadOnlySwitch()
        {
            PortalTestPage.Run("showGridDialog()");

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => this.grid.SetSwitch("Pear", "In stock", on: true));
            StringAssert.Contains(error.Message, "The 'In stock' switch of the 'Pear' row is read-only.");
        }

        [TestMethod]
        public void RefusesToTurnACellThatIsNotASwitch()
        {
            PortalTestPage.Run("showGridDialog()");

            var error = Assert.ThrowsExactly<InvalidOperationException>(() => this.grid.SetSwitch("Apple", "Unit price", on: true));
            StringAssert.Contains(error.Message, "The 'Unit price' cell of the 'Apple' row is not a switch.");
        }

        [TestMethod]
        public void EntersANumberIntoACellAndWaitsUntilItShowsItFormatted()
        {
            PortalTestPage.Run("showGridDialog()");

            this.grid.EnterCellValue("Apple", "Unit price", "1500");

            Assert.IsTrue(this.grid.HasCellValue("Apple", "Unit price", "1 500", out var actual), $"The cell shows '{actual}'.");
            Assert.IsTrue(this.grid.HasCellValue("Apple juice", "Unit price", "800", out actual), $"Another row's cell shows '{actual}'.");
        }

        [TestMethod]
        public void FailsToEnterAValueIntoACellThatDoesNotOpenForEditing()
        {
            PortalTestPage.Run("showGridDialog()");

            var error = Assert.ThrowsExactly<WebDriverTimeoutException>(() => this.grid.EnterCellValue("Apple", "Product", "Banana"));
            StringAssert.Contains(error.Message, "The 'Product' cell of the 'Apple' row did not open for editing; it may be read-only.");
        }

        [TestMethod]
        public void ReportsTheValueACellShowsInsteadOfTheExpectedOne()
        {
            PortalTestPage.Run("showGridDialog()");

            Assert.IsFalse(this.grid.HasCellValue("Apple", "Unit price", "1 300", out var actual));
            Assert.AreEqual("1 200", actual);
        }

        [TestMethod]
        public void TakesTheSameNumberFormattedAsTheEnteredOne()
        {
            Assert.IsTrue(PortalGridManager.ShowsEnteredValue("1 500,00 Kč", "1500"));
            Assert.IsTrue(PortalGridManager.ShowsEnteredValue("1,500", "1500"), "A separator followed by three digits groups thousands.");
            Assert.IsTrue(PortalGridManager.ShowsEnteredValue("12,50", "12,5"));
            Assert.IsTrue(PortalGridManager.ShowsEnteredValue("Delivered weekly", "Delivered weekly"));
        }

        [TestMethod]
        public void DoesNotTakeAnotherNumberOrTextAsTheEnteredOne()
        {
            Assert.IsFalse(PortalGridManager.ShowsEnteredValue("250", "25"), "A number that only starts with the entered one is another number.");
            Assert.IsFalse(PortalGridManager.ShowsEnteredValue("15,00", "1,5"), "A decimal read as a thousands separator gives another number.");
            Assert.IsFalse(PortalGridManager.ShowsEnteredValue("5", "-5"));
            Assert.IsFalse(PortalGridManager.ShowsEnteredValue("Room 12", "Room 1"), "Text is compared as entered.");
        }

        private static string Text(IWebElement cell) => PortalPageManager.NormalizeText(cell?.Text);

        private IWebElement Switch(string row) => PortalGridManager.FindDatasetCell(this.driver, row, "In stock").FindElement(By.CssSelector("button[role='switch']"));
    }
}
