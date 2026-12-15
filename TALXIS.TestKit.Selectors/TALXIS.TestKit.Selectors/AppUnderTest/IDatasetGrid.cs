using System;

namespace TALXIS.TestKit.Selectors
{
    /// <summary>
    /// A field-bound dataset grid (e.g. the TALXIS VirtualDataset control), whose inline row buttons are notification
    /// expressions of the dataset client API (record.expressions.ui.setNotificationsExpression) rather than ribbon commands.
    /// A row button is named by its title, aria-label or text, or, when it shows its label only in a tooltip, by its Fluent
    /// icon name (e.g. <c>ClipboardList</c>). Only a TALXIS Portal is supported.
    /// A cell is found by the name of its row (the text of a cell of the row) and the header of its column, in the grid that
    /// has both, in the topmost dialog when one is shown, otherwise on the page.
    /// </summary>
    public interface IDatasetGrid
    {
        /// <summary>
        /// Checks whether the grid shows a record.
        /// </summary>
        /// <param name="recordId">The record's id.</param>
        /// <returns>Whether the record is shown.</returns>
        bool ContainsRecord(Guid recordId);

        /// <summary>
        /// Clicks a button on a record's row, waiting until it is shown.
        /// </summary>
        /// <param name="recordId">The record's id.</param>
        /// <param name="button">The button's title, aria-label, text or icon name.</param>
        void ClickRowButton(Guid recordId, string button);

        /// <summary>
        /// Checks whether a record's row shows a button; when <paramref name="shown"/> is false, that the record is shown
        /// and the button disappears and stays gone.
        /// </summary>
        /// <param name="recordId">The record's id.</param>
        /// <param name="button">The button's title, aria-label, text or icon name.</param>
        /// <param name="shown">The expected state.</param>
        /// <returns>Whether the expected state was reached.</returns>
        bool IsRowButtonShown(Guid recordId, string button, bool shown);

        /// <summary>
        /// Turns a yes/no switch cell on or off, as a user clicks it, and waits until it shows the state. A switch that
        /// already shows the state is left alone.
        /// </summary>
        /// <param name="row">The row's name, as a cell of the row shows it.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="on">Whether the switch should be on.</param>
        void SetSwitch(string row, string column, bool on);

        /// <summary>
        /// Checks whether a yes/no switch cell is on or off, waiting for the expected state (e.g. of a cell the page
        /// calculates from others).
        /// </summary>
        /// <param name="row">The row's name, as a cell of the row shows it.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="on">The expected state.</param>
        /// <returns>Whether the expected state was reached.</returns>
        bool IsSwitchOn(string row, string column, bool on);

        /// <summary>
        /// Enters a value into a cell, as a user does (double-click, type, Enter), and waits until the cell shows it: the
        /// value as entered, or the same number formatted (thousands separators, decimals, currency). A column with one-click
        /// editing, whose cells always show their editor, is not supported.
        /// </summary>
        /// <param name="row">The row's name, as a cell of the row shows it.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="value">The value.</param>
        void EnterCellValue(string row, string column, string value);

        /// <summary>
        /// Checks whether a cell shows a value, as it is displayed (e.g. a number with its thousands separators), waiting
        /// for it.
        /// </summary>
        /// <param name="row">The row's name, as a cell of the row shows it.</param>
        /// <param name="column">The column's header.</param>
        /// <param name="value">The expected value.</param>
        /// <param name="actual">The value the cell shows.</param>
        /// <returns>Whether the cell shows the expected value.</returns>
        bool HasCellValue(string row, string column, string value, out string actual);
    }
}
