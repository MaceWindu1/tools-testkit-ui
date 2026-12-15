using System;
using TALXIS.TestKit.Selectors.Browser;
using TALXIS.TestKit.Selectors.WebClientManagement;

namespace TALXIS.TestKit.Selectors
{
    /// <summary>
    /// A field-bound dataset grid of a TALXIS Portal (an ag-grid whose rows carry the record id as <c>row-id</c>), found
    /// wherever it is on the page; its cells are looked up in the topmost dialog when one is shown.
    /// </summary>
    public class PortalDatasetGrid : Element, IDatasetGrid
    {
        private readonly PortalGridManager _gridManager;

        public PortalDatasetGrid(WebClient client) : base()
        {
            _gridManager = new PortalGridManager(client);
        }

        /// <inheritdoc/>
        public bool ContainsRecord(Guid recordId) => _gridManager.ContainsDatasetRecord(recordId).Value;

        /// <inheritdoc/>
        public void ClickRowButton(Guid recordId, string button) => _gridManager.ClickDatasetRowButton(recordId, button);

        /// <inheritdoc/>
        public bool IsRowButtonShown(Guid recordId, string button, bool shown) => _gridManager.IsDatasetRowButtonShown(recordId, button, shown).Value;

        /// <inheritdoc/>
        public void SetSwitch(string row, string column, bool on) => _gridManager.SetDatasetSwitch(row, column, on);

        /// <inheritdoc/>
        public bool IsSwitchOn(string row, string column, bool on) => _gridManager.IsDatasetSwitchOn(row, column, on).Value;

        /// <inheritdoc/>
        public void EnterCellValue(string row, string column, string value) => _gridManager.EnterDatasetCellValue(row, column, value);

        /// <inheritdoc/>
        public bool HasCellValue(string row, string column, string value, out string actual)
        {
            actual = _gridManager.GetDatasetCellValue(row, column, value).Value;
            return actual == value;
        }
    }
}
