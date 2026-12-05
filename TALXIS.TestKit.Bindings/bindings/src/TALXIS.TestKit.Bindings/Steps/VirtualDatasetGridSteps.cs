namespace TALXIS.TestKit.Bindings.Steps
{
    using FluentAssertions;
    using Reqnroll;
    using TALXIS.TestKit.Bindings.Extensions;

    /// <summary>
    /// Step bindings for a field-bound dataset grid (e.g. the talxis_TALXIS.PCF.VirtualDataset control), whose inline row
    /// buttons are notification expressions of the dataset client API (record.expressions.ui.setNotificationsExpression)
    /// rather than ribbon commands.
    ///
    /// A test record is found by its id wherever the grid is on the page. A row button is named by its title, aria-label or
    /// text; an icon-only button that shows its label only in a tooltip by its Fluent icon name (e.g. <c>ClipboardList</c>).
    /// A cell is named by its row (the text of a cell of the row) and its column's header, and looked up in the grid that has
    /// both, in the topmost dialog when one is shown (e.g. a wizard's tables). Only a TALXIS Portal is supported.
    /// </summary>
    [Binding]
    public class VirtualDatasetGridSteps : PowerAppsStepDefiner
    {
        /// <summary>
        /// Asserts that a previously created test record is present in the virtual dataset grid.
        /// </summary>
        /// <param name="recordAlias">The alias of the test record.</param>
        [Then(@"the virtual dataset grid should contain '(.*)'")]
        public static void ThenTheVirtualDatasetGridShouldContain(string recordAlias)
        {
            App.DatasetGrid.ContainsRecord(TestDriver.GetTestRecordReference(recordAlias).Id)
                .Should().BeTrue(because: $"'{recordAlias}' should be present in the virtual dataset grid");
        }

        /// <summary>
        /// Clicks an inline notification-expression button on a record's row.
        /// </summary>
        /// <param name="buttonLabel">The button's visible title, aria-label, or text.</param>
        /// <param name="recordAlias">The alias of the test record.</param>
        [When(@"I click the '(.*)' button on '(.*)' in the virtual dataset grid")]
        public static void WhenIClickTheButtonOnInTheVirtualDatasetGrid(string buttonLabel, string recordAlias)
        {
            App.DatasetGrid.ClickRowButton(TestDriver.GetTestRecordReference(recordAlias).Id, buttonLabel);
        }

        /// <summary>
        /// Asserts that an inline notification-expression button is visible on a record's row.
        /// </summary>
        /// <param name="buttonLabel">The button's visible title, aria-label, or text.</param>
        /// <param name="recordAlias">The alias of the test record.</param>
        [Then(@"I should be able to see the '(.*)' button on '(.*)' in the virtual dataset grid")]
        public static void ThenIShouldBeAbleToSeeTheButtonOnInTheVirtualDatasetGrid(string buttonLabel, string recordAlias)
        {
            App.DatasetGrid.IsRowButtonShown(TestDriver.GetTestRecordReference(recordAlias).Id, buttonLabel, shown: true)
                .Should().BeTrue(because: $"the '{buttonLabel}' button should be visible on '{recordAlias}'");
        }

        /// <summary>
        /// Asserts that an inline notification-expression button is not visible on a record's row, waiting for a button
        /// that an action removes when it refreshes the grid.
        /// </summary>
        /// <param name="buttonLabel">The button's visible title, aria-label, or text.</param>
        /// <param name="recordAlias">The alias of the test record.</param>
        [Then(@"I should not be able to see the '(.*)' button on '(.*)' in the virtual dataset grid")]
        public static void ThenIShouldNotBeAbleToSeeTheButtonOnInTheVirtualDatasetGrid(string buttonLabel, string recordAlias)
        {
            App.DatasetGrid.IsRowButtonShown(TestDriver.GetTestRecordReference(recordAlias).Id, buttonLabel, shown: false)
                .Should().BeTrue(because: $"'{recordAlias}' should be shown without the '{buttonLabel}' button");
        }

        /// <summary>
        /// Turns a yes/no switch cell on or off, as a user clicks it; a switch that is already in the state is left alone.
        /// </summary>
        /// <param name="state">'on' or 'off'.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="row">The row's name.</param>
        [When(@"^I turn (on|off) the '(.*)' switch of the '(.*)' row in the virtual dataset grid$")]
        public static void WhenITurnTheSwitchOfTheRowInTheVirtualDatasetGrid(string state, string column, string row)
        {
            App.DatasetGrid.SetSwitch(row, column, state == "on");
        }

        /// <summary>
        /// Asserts that a yes/no switch cell is on or off, waiting for it (e.g. a cell the page calculates from others).
        /// </summary>
        /// <param name="column">The column's header.</param>
        /// <param name="row">The row's name.</param>
        /// <param name="state">'on' or 'off'.</param>
        [Then(@"^the '(.*)' switch of the '(.*)' row in the virtual dataset grid should be (on|off)$")]
        public static void ThenTheSwitchOfTheRowInTheVirtualDatasetGridShouldBe(string column, string row, string state)
        {
            App.DatasetGrid.IsSwitchOn(row, column, state == "on")
                .Should().BeTrue(because: $"the '{column}' switch of the '{row}' row should be {state}");
        }

        /// <summary>
        /// Enters a value into a cell, as a user does (double-click, type, Enter), and waits until the cell shows it.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="row">The row's name.</param>
        [When(@"I enter '(.*)' into the '(.*)' cell of the '(.*)' row in the virtual dataset grid")]
        public static void WhenIEnterIntoTheCellOfTheRowInTheVirtualDatasetGrid(string value, string column, string row)
        {
            App.DatasetGrid.EnterCellValue(row, column, value.ReplaceTemplatedText(TestConfig.Parameters));
        }

        /// <summary>
        /// Asserts that a cell shows a value as it is displayed (e.g. a number with its thousands separators).
        /// </summary>
        /// <param name="value">The expected value.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="row">The row's name.</param>
        [Then(@"I should be able to see a value of '(.*)' in the '(.*)' cell of the '(.*)' row in the virtual dataset grid")]
        public static void ThenIShouldBeAbleToSeeAValueInTheCellOfTheRowInTheVirtualDatasetGrid(string value, string column, string row)
        {
            var expected = value.ReplaceTemplatedText(TestConfig.Parameters);
            App.DatasetGrid.HasCellValue(row, column, expected, out var actual)
                .Should().BeTrue(because: $"the '{column}' cell of the '{row}' row should show '{expected}', not '{actual}'");
        }
    }
}
