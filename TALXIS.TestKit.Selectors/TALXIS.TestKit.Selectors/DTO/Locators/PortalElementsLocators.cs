using System;
using OpenQA.Selenium;
using TALXIS.TestKit.Selectors.Browser;

namespace TALXIS.TestKit.Selectors.DTO.Locators
{
    internal static class PortalPageElementsLocators
    {
        internal static string ErrorIcon => PortalElements.Css[PortalReference.Page.ErrorIcon];
        internal static string ModalSelector => PortalElements.Css[PortalReference.Page.Modal];
        internal static By Modal => By.CssSelector(ModalSelector);
        internal static By ContextualMenu => By.CssSelector(PortalElements.Css[PortalReference.Page.ContextualMenu]);
        internal static By OverflowButton => By.CssSelector(PortalElements.Css[PortalReference.Page.OverflowButton]);
        internal static By Ribbon => By.CssSelector(PortalElements.Css[PortalReference.Page.Ribbon]);
        internal static By GlobalRibbon => By.CssSelector(PortalElements.Css[PortalReference.Page.GlobalRibbon]);
    }

    internal static class PortalNavigationElementsLocators
    {
        internal const string ItemIdPrefix = "sitemap-entity-";
        internal static By HorizontalItems => By.CssSelector(PortalElements.Css[PortalReference.Navigation.HorizontalItems]);
        internal static By VerticalItems => By.CssSelector(PortalElements.Css[PortalReference.Navigation.VerticalItems]);
        internal static By AreaItems => By.CssSelector(PortalElements.Css[PortalReference.Navigation.AreaItems]);
        internal static By AreaBars => By.CssSelector(PortalElements.Css[PortalReference.Navigation.AreaBars]);
        internal static By MenuArea => By.CssSelector(PortalElements.Css[PortalReference.Navigation.MenuArea]);
    }

    internal static class PortalTabElementsLocators
    {
        internal const string TabIdPrefix = "tablist-";
        internal static By Bars => By.CssSelector(PortalElements.Css[PortalReference.Tabs.Bars]);
        internal static By Tab => By.CssSelector(PortalElements.Css[PortalReference.Tabs.Tab]);
        internal static By MenuTab => By.CssSelector(PortalElements.Css[PortalReference.Tabs.MenuTab]);
    }

    internal static class PortalFormElementsLocators
    {
        internal static By FormDialog => By.XPath(PortalElements.Xpath[PortalReference.Form.FormDialog]);
        internal static By FieldCell(string labelOrName) => By.XPath(PortalElements.Xpath[PortalReference.Form.FieldCell]
            .Replace("[LABEL]", labelOrName.ToXPathLiteral())
            .Replace("[NAMEPREFIX]", (labelOrName + ".").ToXPathLiteral()));
        internal static By RequiredIndicator => By.CssSelector(PortalElements.Css[PortalReference.Form.RequiredIndicator]);
        internal static By LockIcon => By.XPath(PortalElements.Xpath[PortalReference.Form.LockIcon]);
        internal static By HeaderTitle => By.CssSelector(PortalElements.Css[PortalReference.Form.HeaderTitle]);
        internal static By LookupControl => By.CssSelector(PortalElements.Css[PortalReference.Form.LookupControl]);
        internal static By LookupValue => By.CssSelector(PortalElements.Css[PortalReference.Form.LookupValue]);
        internal static By LookupRemove => By.XPath(PortalElements.Xpath[PortalReference.Form.LookupRemove]);
        internal static By LookupInput => By.CssSelector(PortalElements.Css[PortalReference.Form.LookupInput]);
        internal static By LookupSuggestions => By.XPath(PortalElements.Xpath[PortalReference.Form.LookupSuggestions]);
        internal static By CellOfControl => By.XPath(PortalElements.Xpath[PortalReference.Form.CellOfControl]);
        internal static By DateInput => By.CssSelector(PortalElements.Css[PortalReference.Form.DateInput]);
        internal static By Calendar => By.CssSelector(PortalElements.Css[PortalReference.Form.Calendar]);
        internal static By CalendarPickerHeader => By.CssSelector(PortalElements.Css[PortalReference.Form.CalendarPickerHeader]);
        internal static By CalendarPickerNavigation => By.CssSelector(PortalElements.Css[PortalReference.Form.CalendarPickerNavigation]);
        internal static By CalendarPickerItems => By.CssSelector(PortalElements.Css[PortalReference.Form.CalendarPickerItems]);
        internal static By CalendarDaysOfShownMonth => By.CssSelector(PortalElements.Css[PortalReference.Form.CalendarDaysOfShownMonth]);
        internal static By CalendarSelectedDay => By.CssSelector(PortalElements.Css[PortalReference.Form.CalendarSelectedDay]);
        internal static By DialogRibbon => By.CssSelector(PortalElements.Css[PortalReference.Form.DialogRibbon]);
        internal static By TextInput => By.CssSelector(PortalElements.Css[PortalReference.Form.TextInput]);
        internal static By ValueInput => By.CssSelector(PortalElements.Css[PortalReference.Form.ValueInput]);
        internal static By OptionSetInput => By.CssSelector(PortalElements.Css[PortalReference.Form.OptionSetInput]);
        internal static By OptionSetOpen => By.CssSelector(PortalElements.Css[PortalReference.Form.OptionSetOpen]);
        internal static By OptionSetOption(string label) => By.XPath(PortalElements.Xpath[PortalReference.Form.OptionSetOption].Replace("[LABEL]", label.ToXPathLiteral()));
        internal static By ReadOnlyValue => By.CssSelector(PortalElements.Css[PortalReference.Form.ReadOnlyValue]);
    }

    internal static class PortalDialogElementsLocators
    {
        internal static By Modal => By.XPath(PortalElements.Xpath[PortalReference.Dialog.Modal]);
        internal static By MessageDialog => By.XPath(PortalElements.Xpath[PortalReference.Dialog.MessageDialog]);
        internal static By Button(string label) => By.XPath(PortalElements.Xpath[PortalReference.Dialog.Button].Replace("[LABEL]", label.ToXPathLiteral()));
        internal static By FooterButton(string label) => By.XPath(PortalElements.Xpath[PortalReference.Dialog.FooterButton].Replace("[LABEL]", label.ToXPathLiteral()));
        internal static By CloseButton => By.CssSelector(PortalElements.Css[PortalReference.Dialog.CloseButton]);
        internal static By ConfirmButton => By.CssSelector(PortalElements.Css[PortalReference.Dialog.ConfirmButton]);
        internal static By CancelButton => By.CssSelector(PortalElements.Css[PortalReference.Dialog.CancelButton]);
        internal static By ChoiceOption(string label) => By.XPath(PortalElements.Xpath[PortalReference.Dialog.ChoiceOption].Replace("[LABEL]", label.ToXPathLiteral()));
        internal static By MessageTitle => By.CssSelector(PortalElements.Css[PortalReference.Dialog.MessageTitle]);
        internal static By Title => By.CssSelector(PortalElements.Css[PortalReference.Dialog.Title]);
        internal static By StepContent => By.CssSelector(PortalElements.Css[PortalReference.Dialog.StepContent]);
        internal static By Text(string text) => By.XPath(PortalElements.Xpath[PortalReference.Dialog.Text].Replace("[LABEL]", text.ToXPathLiteral()));
    }

    internal static class PortalGridElementsLocators
    {
        // The column of the row ribbons (the inline commands) of a grid.
        internal const string RibbonButtonsColumnSuffix = "gridRibbonButtons";

        internal static By SubGridRoot(string name) => By.CssSelector(PortalElements.Css[PortalReference.Grid.SubGridRoot].Replace("[NAME]", name));
        internal static By SubGridRibbon => By.XPath(PortalElements.Xpath[PortalReference.Grid.SubGridRibbon]);
        internal static string RowsSelector => PortalElements.Css[PortalReference.Grid.Rows];
        internal static string GroupHeadersSelector => PortalElements.Css[PortalReference.Grid.GroupHeaders];
        internal static By Rows => By.CssSelector(RowsSelector);
        internal static By RowsAndGroupHeaders => By.CssSelector($"{RowsSelector}, {GroupHeadersSelector}");
        internal static By RowsOfRecord(Guid recordId) => By.CssSelector(PortalElements.Css[PortalReference.Grid.RowsOfRecord].Replace("[ID]", recordId.ToString("D")));
        internal static By RowsWithRowId(string rowId) => By.CssSelector(PortalElements.Css[PortalReference.Grid.RowsWithRowId].Replace("[ID]", rowId));
        internal static By RowCells => By.CssSelector(PortalElements.Css[PortalReference.Grid.RowCells]);
        internal static By RowChecks => By.CssSelector(PortalElements.Css[PortalReference.Grid.RowChecks]);
        internal static By CheckboxInput => By.CssSelector(PortalElements.Css[PortalReference.Grid.CheckboxInput]);
        internal static By RowOfCell => By.XPath(PortalElements.Xpath[PortalReference.Grid.RowOfCell]);
        internal static By RowButton(string label) => By.XPath(PortalElements.Xpath[PortalReference.Grid.RowButton].Replace("[LABEL]", label.ToXPathLiteral()));
        internal static By RowInteractiveContent => By.CssSelector(PortalElements.Css[PortalReference.Grid.RowInteractiveContent]);
        internal static By Headers => By.CssSelector(PortalElements.Css[PortalReference.Grid.Headers]);
        internal static By CellsOfColumn(string columnKey) => By.CssSelector(PortalElements.Css[PortalReference.Grid.CellsOfColumn].Replace("[COLUMN]", columnKey));
        internal static By CellOfColumn(string columnKey) => By.CssSelector(PortalElements.Css[PortalReference.Grid.CellOfColumn].Replace("[COLUMN]", columnKey));
        internal static By ListRoot => By.CssSelector(PortalElements.Css[PortalReference.Grid.ListRoot]);
        internal static By GroupHeaderCellsOfColumn(string columnKey) => By.CssSelector(PortalElements.Css[PortalReference.Grid.GroupHeaderCellsOfColumn].Replace("[COLUMN]", columnKey));
        internal static By GroupHeaderOfCell => By.XPath(PortalElements.Xpath[PortalReference.Grid.GroupHeaderOfCell]);
        internal static By GroupExpander => By.CssSelector(PortalElements.Css[PortalReference.Grid.GroupExpander]);
        internal static By GroupOfHeader => By.XPath(PortalElements.Xpath[PortalReference.Grid.GroupOfHeader]);
        internal static By GroupRows => By.CssSelector(PortalElements.Css[PortalReference.Grid.GroupRows]);
        internal static By GridRoot => By.CssSelector(PortalElements.Css[PortalReference.Grid.GridRoot]);
        internal static By GridLoadingOverlay => By.CssSelector(PortalElements.Css[PortalReference.Grid.GridLoadingOverlay]);
        internal static By LegacyView => By.CssSelector(PortalElements.Css[PortalReference.Grid.LegacyView]);
        internal static By LegacyViewLoaded => By.CssSelector(PortalElements.Css[PortalReference.Grid.LegacyViewLoaded]);
        internal static By Command => By.CssSelector(PortalElements.Css[PortalReference.Grid.Command]);
        internal static By MenuCommand => By.CssSelector(PortalElements.Css[PortalReference.Grid.MenuCommand]);
        internal static By CommandIcon => By.CssSelector(PortalElements.Css[PortalReference.Grid.CommandIcon]);
        internal static By CommandsLoading => By.CssSelector(PortalElements.Css[PortalReference.Grid.CommandsLoading]);
        internal static By ListSearchInput => By.CssSelector(PortalElements.Css[PortalReference.Grid.ListSearchInput]);
        internal static By ListOverflowButton => By.CssSelector(PortalElements.Css[PortalReference.Grid.ListOverflowButton]);
        internal static By ListOverflowSearchInput => By.CssSelector(PortalElements.Css[PortalReference.Grid.ListOverflowSearchInput]);
        internal static By ListRow(int index) => By.CssSelector(PortalElements.Css[PortalReference.Grid.ListRows].Replace("[INDEX]", index.ToString()));
        internal static By RecordLink => By.CssSelector(PortalElements.Css[PortalReference.Grid.RecordLink]);
    }

    internal static class PortalAppSwitcherElementsLocators
    {
        internal static By Launcher => By.CssSelector(PortalElements.Css[PortalReference.AppSwitcher.Launcher]);
        internal static By Tile(string appName) => By.XPath(PortalElements.Xpath[PortalReference.AppSwitcher.Tile].Replace("[LABEL]", appName.ToXPathLiteral()));
    }

    internal static class PortalLoginElementsLocators
    {
        internal static By B2CSignInName => By.CssSelector(PortalElements.Css[PortalReference.Login.B2CSignInName]);
        internal static By B2CPassword => By.CssSelector(PortalElements.Css[PortalReference.Login.B2CPassword]);
        internal static By B2CSignIn => By.CssSelector(PortalElements.Css[PortalReference.Login.B2CSignIn]);
        internal static By B2CIdentityProvider(string name) => By.XPath(PortalElements.Xpath[PortalReference.Login.B2CIdentityProvider].Replace("[NAME]", name.ToXPathLiteral()));
        internal static By SignInLink => By.XPath(PortalElements.Xpath[PortalReference.Login.SignInLink]);
        internal static By B2BEmail => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BEmail]);
        internal static By B2BPassword => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BPassword]);
        internal static By B2BVerificationCodeOption => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BVerificationCodeOption]);
        internal static By B2BOneTimeCode => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BOneTimeCode]);
        internal static By B2BOneTimeCodeError => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BOneTimeCodeError]);
        internal static By B2BStaySignedIn => By.CssSelector(PortalElements.Css[PortalReference.Login.B2BStaySignedIn]);
        internal static By B2BNotNow => By.XPath(PortalElements.Xpath[PortalReference.Login.B2BNotNow]);
    }
}
