using System.Collections.Generic;

namespace TALXIS.TestKit.Selectors
{
    /// <summary>
    /// The keys of the TALXIS Portal selectors in <see cref="PortalElements"/>, kept apart from those of model-driven apps
    /// (<see cref="AppReference"/>) so that a change for one UI cannot break the other.
    /// </summary>
    public static class PortalReference
    {
        public static class Page
        {
            public static string ErrorIcon = "Portal_Page_ErrorIcon";
            public static string Modal = "Portal_Page_Modal";
            public static string ContextualMenu = "Portal_Page_ContextualMenu";
            public static string OverflowButton = "Portal_Page_OverflowButton";
            public static string Ribbon = "Portal_Page_Ribbon";
            public static string GlobalRibbon = "Portal_Page_GlobalRibbon";
        }

        public static class Navigation
        {
            public static string HorizontalItems = "Portal_Navigation_HorizontalItems";
            public static string VerticalItems = "Portal_Navigation_VerticalItems";
            public static string AreaItems = "Portal_Navigation_AreaItems";
            public static string AreaBars = "Portal_Navigation_AreaBars";
            public static string MenuArea = "Portal_Navigation_MenuArea";
        }

        public static class Tabs
        {
            public static string Bars = "Portal_Tabs_Bars";
            public static string Tab = "Portal_Tabs_Tab";
            public static string MenuTab = "Portal_Tabs_MenuTab";
        }

        public static class Form
        {
            public static string HeaderTitle = "Portal_Form_HeaderTitle";
            public static string FormDialog = "Portal_Form_FormDialog";
            public static string FieldCell = "Portal_Form_FieldCell";
            public static string RequiredIndicator = "Portal_Form_RequiredIndicator";
            public static string LockIcon = "Portal_Form_LockIcon";
            public static string LookupControl = "Portal_Form_LookupControl";
            public static string LookupValue = "Portal_Form_LookupValue";
            public static string LookupRemove = "Portal_Form_LookupRemove";
            public static string LookupInput = "Portal_Form_LookupInput";
            public static string LookupSuggestions = "Portal_Form_LookupSuggestions";
            public static string CellOfControl = "Portal_Form_CellOfControl";
            public static string DateInput = "Portal_Form_DateInput";
            public static string Calendar = "Portal_Form_Calendar";
            public static string CalendarPickerHeader = "Portal_Form_CalendarPickerHeader";
            public static string CalendarPickerNavigation = "Portal_Form_CalendarPickerNavigation";
            public static string CalendarPickerItems = "Portal_Form_CalendarPickerItems";
            public static string CalendarDaysOfShownMonth = "Portal_Form_CalendarDaysOfShownMonth";
            public static string CalendarSelectedDay = "Portal_Form_CalendarSelectedDay";
            public static string DialogRibbon = "Portal_Form_DialogRibbon";
            public static string TextInput = "Portal_Form_TextInput";
            public static string ValueInput = "Portal_Form_ValueInput";
            public static string OptionSetInput = "Portal_Form_OptionSetInput";
            public static string OptionSetOpen = "Portal_Form_OptionSetOpen";
            public static string OptionSetOption = "Portal_Form_OptionSetOption";
            public static string ReadOnlyValue = "Portal_Form_ReadOnlyValue";
        }

        public static class Dialog
        {
            public static string Modal = "Portal_Dialog_Modal";
            public static string MessageDialog = "Portal_Dialog_MessageDialog";
            public static string Button = "Portal_Dialog_Button";
            public static string FooterButton = "Portal_Dialog_FooterButton";
            public static string CloseButton = "Portal_Dialog_CloseButton";
            public static string ConfirmButton = "Portal_Dialog_ConfirmButton";
            public static string CancelButton = "Portal_Dialog_CancelButton";
            public static string ChoiceOption = "Portal_Dialog_ChoiceOption";
            public static string MessageTitle = "Portal_Dialog_MessageTitle";
            public static string Title = "Portal_Dialog_Title";
            public static string StepContent = "Portal_Dialog_StepContent";
            public static string Text = "Portal_Dialog_Text";
        }

        public static class Grid
        {
            public static string SubGridRoot = "Portal_Grid_SubGridRoot";
            public static string SubGridRibbon = "Portal_Grid_SubGridRibbon";
            public static string Rows = "Portal_Grid_Rows";
            public static string RowsOfRecord = "Portal_Grid_RowsOfRecord";
            public static string RowsWithRowId = "Portal_Grid_RowsWithRowId";
            public static string RowCells = "Portal_Grid_RowCells";
            public static string RowChecks = "Portal_Grid_RowChecks";
            public static string CheckboxInput = "Portal_Grid_CheckboxInput";
            public static string RowOfCell = "Portal_Grid_RowOfCell";
            public static string RowButton = "Portal_Grid_RowButton";
            public static string RowInteractiveContent = "Portal_Grid_RowInteractiveContent";
            public static string Headers = "Portal_Grid_Headers";
            public static string CellsOfColumn = "Portal_Grid_CellsOfColumn";
            public static string CellOfColumn = "Portal_Grid_CellOfColumn";
            public static string ListRoot = "Portal_Grid_ListRoot";
            public static string GroupHeaders = "Portal_Grid_GroupHeaders";
            public static string GroupHeaderCellsOfColumn = "Portal_Grid_GroupHeaderCellsOfColumn";
            public static string GroupHeaderOfCell = "Portal_Grid_GroupHeaderOfCell";
            public static string GroupExpander = "Portal_Grid_GroupExpander";
            public static string GroupOfHeader = "Portal_Grid_GroupOfHeader";
            public static string GroupRows = "Portal_Grid_GroupRows";
            public static string GridRoot = "Portal_Grid_GridRoot";
            public static string GridLoadingOverlay = "Portal_Grid_GridLoadingOverlay";
            public static string LegacyView = "Portal_Grid_LegacyView";
            public static string LegacyViewLoaded = "Portal_Grid_LegacyViewLoaded";
            public static string Command = "Portal_Grid_Command";
            public static string MenuCommand = "Portal_Grid_MenuCommand";
            public static string CommandIcon = "Portal_Grid_CommandIcon";
            public static string CommandsLoading = "Portal_Grid_CommandsLoading";
            public static string ListSearchInput = "Portal_Grid_ListSearchInput";
            public static string ListOverflowButton = "Portal_Grid_ListOverflowButton";
            public static string ListOverflowSearchInput = "Portal_Grid_ListOverflowSearchInput";
            public static string ListRows = "Portal_Grid_ListRows";
            public static string RecordLink = "Portal_Grid_RecordLink";
        }

        public static class AppSwitcher
        {
            public static string Launcher = "Portal_AppSwitcher_Launcher";
            public static string Tile = "Portal_AppSwitcher_Tile";
        }

        public static class Login
        {
            public static string B2CSignInName = "Portal_Login_B2C_SignInName";
            public static string B2CPassword = "Portal_Login_B2C_Password";
            public static string B2CSignIn = "Portal_Login_B2C_SignIn";
            public static string B2CIdentityProvider = "Portal_Login_B2C_IdentityProvider";
            public static string SignInLink = "Portal_Login_SignInLink";
            public static string B2BEmail = "Portal_Login_B2B_Email";
            public static string B2BPassword = "Portal_Login_B2B_Password";
            public static string B2BVerificationCodeOption = "Portal_Login_B2B_VerificationCodeOption";
            public static string B2BOneTimeCode = "Portal_Login_B2B_OneTimeCode";
            public static string B2BOneTimeCodeError = "Portal_Login_B2B_OneTimeCodeError";
            public static string B2BStaySignedIn = "Portal_Login_B2B_StaySignedIn";
            public static string B2BNotNow = "Portal_Login_B2B_NotNow";
        }
    }

    /// <summary>
    /// The selectors of the TALXIS Portal markup. The portal renders Fluent UI and ag-grid, whose markup is matched most
    /// clearly by CSS selectors, so the selectors are CSS (<see cref="Css"/>) unless they need XPath (<see cref="Xpath"/>):
    /// a text, an ancestor or a negation. <c>[NAME]</c>, <c>[ID]</c> and <c>[COLUMN]</c> are replaced with a control name, a
    /// record id and a column key; <c>[LABEL]</c> and <c>[NAMEPREFIX]</c> with XPath string literals.
    /// </summary>
    public static class PortalElements
    {
        private const string Cell = "div[contains(concat(' ', normalize-space(@class), ' '), ' TALXIS__form__cell ')]";
        private const string CellMatch = "[.//label[contains(@class, 'TALXIS__form__cell__label') and @title=[LABEL]] or .//div[starts-with(@data-id, [NAMEPREFIX])]]";
        private const string Modal = "//div[@role='dialog' or @role='alertdialog']";
        private const string RowAncestor = "contains(concat(' ', normalize-space(@class), ' '), ' ag-row ') or contains(concat(' ', normalize-space(@class), ' '), ' ms-DetailsRow ')";

        public static Dictionary<string, string> Css = new Dictionary<string, string>()
        {
            // Page
            { "Portal_Page_ErrorIcon", ".TALXIS-Portal-errorDialog-title-icon" },
            { "Portal_Page_Modal", "div[role='dialog'], div[role='alertdialog']" },
            { "Portal_Page_ContextualMenu", ".ms-ContextualMenu" },
            { "Portal_Page_OverflowButton", ".ms-CommandBar-overflowButton" },
            // The ribbon of a page is a child of the page section (the homepage view ribbon of a view page, the form ribbon of a
            // record page); the ribbons of subgrids are nested deeper, and the global ribbon is in the header.
            { "Portal_Page_Ribbon", "main.TALXIS__portal__content > section > .TALXIS__ribbon" },
            { "Portal_Page_GlobalRibbon", "header.TALXIS__portal__header .TALXIS__ribbon" },

            // Navigation
            { "Portal_Navigation_HorizontalItems", "[data-id^='sitemap-entity-']" },
            { "Portal_Navigation_VerticalItems", ".TALXIS__navigation--vertical .ms-Nav-link" },
            { "Portal_Navigation_AreaItems", ".TALXIS__tab-bar button[role='menuitem'][title]:not([data-id^='tablist-'])" },
            { "Portal_Navigation_AreaBars", ".TALXIS__tab-bar:not(.TALXIS__form__tab)" },
            { "Portal_Navigation_MenuArea", ".ms-ContextualMenu button[role='menuitem']" },

            // App switcher: the button of the header that opens it.
            { "Portal_AppSwitcher_Launcher", "button[class*='Navbar_appSwitcherButton']" },

            // Tabs
            { "Portal_Tabs_Bars", ".TALXIS__form__tab" },
            { "Portal_Tabs_Tab", "[data-id^='tablist-']" },
            { "Portal_Tabs_MenuTab", ".ms-ContextualMenu [data-id^='tablist-']" },

            // Form
            { "Portal_Form_RequiredIndicator", ".TALXIS__form__cell__required-indicator" },
            { "Portal_Form_LookupControl", ".talxis__lookupControl" },
            { "Portal_Form_HeaderTitle", "[class*='FormPage_formHeader'] .ms-Persona-primaryText" },
            { "Portal_Form_LookupValue", ".talxis__lookupControl button[data-entity]" },
            { "Portal_Form_LookupInput", "input.ms-BasePicker-input" },
            { "Portal_Form_DateInput", "input[id^='DatePicker']" },
            { "Portal_Form_Calendar", ".ms-DatePicker-callout" },
            { "Portal_Form_CalendarPickerHeader", "[class*='monthPickerWrapper'] button[class*='currentItemButton']" },
            { "Portal_Form_CalendarPickerNavigation", "[class*='monthPickerWrapper'] button[class*='navigationButton']" },
            { "Portal_Form_CalendarPickerItems", "[class*='monthPickerWrapper'] button[class*='itemButton']" },
            { "Portal_Form_CalendarDaysOfShownMonth", "td[class*='dayCell']:not([class*='dayOutsideNavigatedMonth']) button[class*='dayButton']" },
            { "Portal_Form_CalendarSelectedDay", "td[class*='daySelected'] button[class*='dayButton']" },
            { "Portal_Form_TextInput", "textarea, input.ms-TextField-field" },
            { "Portal_Form_ValueInput", "textarea, input.ms-TextField-field, input.ms-ComboBox-Input" },
            { "Portal_Form_DialogRibbon", ".TALXIS__ribbon" },
            { "Portal_Form_OptionSetInput", "input.ms-ComboBox-Input" },
            { "Portal_Form_OptionSetOpen", ".ms-ComboBox.is-open" },
            { "Portal_Form_ReadOnlyValue", "[data-id$='fieldControl_container'], [data-id*='.fieldControl']" },

            // Dialog
            { "Portal_Dialog_CloseButton", ".ms-Dialog-button--close, .ms-Panel-closeButton" },
            { "Portal_Dialog_ConfirmButton", ".ms-Dialog-actions .ms-Button--primary" },
            { "Portal_Dialog_CancelButton", ".ms-Dialog-actions .ms-Button--default" },
            { "Portal_Dialog_MessageTitle", ".ms-Dialog-title" },
            { "Portal_Dialog_Title", ".ms-Dialog-title, .ms-Panel-headerText" },
            { "Portal_Dialog_StepContent", ".TALXIS__form__tab-content, .ms-Dialog-content" },

            // Grid
            { "Portal_Grid_SubGridRoot", "[data-id='dataSetRoot_[NAME]']" },
            { "Portal_Grid_Rows", ".ag-row[row-id], .ms-DetailsRow" },
            { "Portal_Grid_RowsOfRecord", ".ag-row[row-id='[ID]' i]" },
            { "Portal_Grid_RowsWithRowId", ".ag-row[row-id='[ID]']" },
            { "Portal_Grid_RowCells", ".ag-cell[col-id], .ms-DetailsRow-cell[data-automation-key]" },
            { "Portal_Grid_RowChecks", ".ms-Checkbox, .ms-DetailsRow-check" },
            { "Portal_Grid_CheckboxInput", "input[type='checkbox']" },
            { "Portal_Grid_RowInteractiveContent", "a, button, input, [role='link'], [role='button']" },
            { "Portal_Grid_Headers", ".ag-header-cell[col-id], .ms-DetailsHeader-cell[data-item-key]" },
            { "Portal_Grid_CellsOfColumn", ".ag-row .ag-cell[col-id='[COLUMN]'], .ms-DetailsRow .ms-DetailsRow-cell[data-automation-key='[COLUMN]']" },
            { "Portal_Grid_GroupHeaders", ".ms-GroupHeader" },
            { "Portal_Grid_CellOfColumn", ".ag-cell[col-id='[COLUMN]']" },
            { "Portal_Grid_ListRoot", "main.TALXIS__portal__content > section.TALXIS__portal__view-page" },
            { "Portal_Grid_GroupHeaderCellsOfColumn", ".ms-GroupHeader .ms-DetailsRow-cell[data-automation-key='[COLUMN]']" },
            { "Portal_Grid_GroupExpander", ".ms-GroupHeader-expand" },
            { "Portal_Grid_GroupRows", ".ms-DetailsRow" },
            { "Portal_Grid_GridRoot", ".ag-root" },
            { "Portal_Grid_GridLoadingOverlay", ".ag-overlay-loading-wrapper" },
            { "Portal_Grid_LegacyView", ".ms-DetailsList" },
            { "Portal_Grid_LegacyViewLoaded", ".ms-DetailsRow, .ms-GroupHeader, .TALXIS-Portal-View-noData" },
            { "Portal_Grid_Command", "[data-command]" },
            { "Portal_Grid_MenuCommand", ".ms-ContextualMenu [data-command], .ms-ContextualMenu button[role='menuitem'], .ms-Callout button[role='menuitem']" },
            { "Portal_Grid_CommandIcon", "svg[data-src], img[src]" },
            { "Portal_Grid_CommandsLoading", ".ms-Shimmer-container" },
            // The list of a view page: its search is the only text field of the page's command bar, and its rows are the
            // ones of the center columns, numbered from 0 in the order shown (the pinned columns repeat the rows).
            { "Portal_Grid_ListSearchInput", "main.TALXIS__portal__content > section.TALXIS__portal__view-page .TALXIS__command-bar input.ms-TextField-field" },
            // A narrow window moves the search into the menu of the command bar's "..." button, which is rendered in a callout outside the page.
            { "Portal_Grid_ListOverflowButton", "main.TALXIS__portal__content > section.TALXIS__portal__view-page button.ms-CommandBar-overflowButton" },
            { "Portal_Grid_ListOverflowSearchInput", ".ms-Callout input.ms-TextField-field" },
            { "Portal_Grid_ListRows","main.TALXIS__portal__content > section.TALXIS__portal__view-page .ag-center-cols-container .ag-row[row-index='[INDEX]']" },
            { "Portal_Grid_RecordLink", "a.ms-Link" },

            // Login (the Azure AD B2C local-account sign-in page; its name field is #email when the accounts sign in with their email address)
            { "Portal_Login_B2C_SignInName", "#signInName, #email" },
            { "Portal_Login_B2C_Password", "#password" },
            { "Portal_Login_B2C_SignIn", "#next" },

            // Login (the Microsoft Entra ID sign-in page)
            { "Portal_Login_B2B_Email", "input[type='email']" },
            { "Portal_Login_B2B_Password", "input[type='password']" },
            { "Portal_Login_B2B_VerificationCodeOption", "[data-value='PhoneAppOTP']" },
            { "Portal_Login_B2B_OneTimeCode", "input[name='otc']" },
            // The message under the code ("You didn't enter the expected verification code"), shown only after Entra ID rejected a code.
            { "Portal_Login_B2B_OneTimeCodeError", "#idSpan_SAOTCC_Error_OTC" },
            { "Portal_Login_B2B_StaySignedIn", "#idSIButton9" },
        };

        public static Dictionary<string, string> Xpath = new Dictionary<string, string>()
        {
            // Login: Microsoft Entra ID offers to set up another sign-in method ("Keep your account secure") and lets it be put off.
            { "Portal_Login_B2B_NotNow", "//*[(self::a or self::button or self::input) and (normalize-space()='Not now' or @value='Not now')]" },

            // Login: the Azure AD B2C page offers the identity providers it federates with (e.g. an organization's Entra ID) as
            // buttons next to the local-account form, with the provider's name as their id and their label.
            { "Portal_Login_B2C_IdentityProvider", "//button[contains(@class, 'claims-provider-selection') and (@id=[NAME] or normalize-space()=[NAME])]" },

            // Login: a portal that does not redirect a visitor to the sign-in page lists its applications with a "Sign in" link.
            { "Portal_Login_SignInLink", "//a[.//span[normalize-space()='Sign in']]" },

            // Form: the innermost form cell with the label or control, since a cell can host a nested form (e.g. the detail
            // of the record selected in a subgrid), whose cells it then contains.
            { "Portal_Form_FormDialog", Modal + "[.//section[contains(@class, 'TALXIS__form')]]" },
            { "Portal_Form_FieldCell", ".//" + Cell + CellMatch + "[not(.//" + Cell + CellMatch + ")]" },
            { "Portal_Form_LockIcon", ".//i[contains(@class, 'TALXIS__form__cell__lockIcon') and not(contains(@class, 'TALXIS__form__cell__lockIcon--hidden'))]" },
            { "Portal_Form_LookupRemove", ".//button[.//i[@data-icon-name='Cancel']]" },
            { "Portal_Form_LookupSuggestions", "//div[contains(@class, 'TALXIS__tag-picker__suggestions')]//button[@role='option']"
                + "|//*[@role='menuitem'][.//div[contains(@class, 'TALXIS__tag-picker__suggestions__wrapper')]]" },
            { "Portal_Form_CellOfControl", "./ancestor::" + Cell + "[1]" },
            { "Portal_Form_OptionSetOption", "//button[contains(@class, 'ms-ComboBox-option') and @title=[LABEL]]" },

            // App switcher: the dialog that lists the apps; an app's tile is a card whose title is the app's name.
            // The switcher that a fresh sign-in shows lists the apps as cards; the one that the header button opens, as navigation links.
            { "Portal_AppSwitcher_Tile", "//div[contains(@class, 'TALXIS__dialog--app-switcher')]//div[contains(@class, 'ms-DocumentCardTitle') and @role='button' and normalize-space()=[LABEL]]"
                + "|//div[@role='dialog']//a[contains(@class, 'ms-Button--action') and @title=[LABEL]]" },

            // Dialog
            { "Portal_Dialog_Modal", Modal },
            { "Portal_Dialog_MessageDialog", Modal + "[not(.//section[contains(@class, 'TALXIS__form')])]" },
            // A footer button, or any button labelled by its title or aria-label (e.g. an icon button in a grid on the dialog).
            { "Portal_Dialog_Button", ".//div[contains(@class, 'ms-Dialog-actions') or contains(@class, 'ms-Panel-footer')]//button[.//span[contains(@class, 'ms-Button-label') and normalize-space()=[LABEL]]] | .//button[@title=[LABEL] or @aria-label=[LABEL]]" },
            { "Portal_Dialog_FooterButton", ".//div[contains(@class, 'ms-Dialog-actions') or contains(@class, 'ms-Panel-footer')]//button[.//span[contains(@class, 'ms-Button-label') and normalize-space()=[LABEL]]]" },
            { "Portal_Dialog_ChoiceOption", ".//label[contains(@class, 'ms-ChoiceField-field')][.//span[contains(@class, 'ms-ChoiceFieldLabel') and normalize-space()=[LABEL]]]" },
            { "Portal_Dialog_Text", ".//*[contains(text(), [LABEL])]" },

            // Grid: the subgrid's ribbon is rendered before the subgrid root, in the view page section, and the rows' own
            // ribbons are left out.
            { "Portal_Grid_SubGridRibbon", "./ancestor::section[contains(@class, 'TALXIS__portal__view-page')][1]//div[contains(@class, 'TALXIS__ribbon') and not(ancestor::div[" + RowAncestor + " or contains(concat(' ', normalize-space(@class), ' '), ' ms-GroupHeader ')])]" },
            { "Portal_Grid_RowOfCell", "./ancestor::div[" + RowAncestor + "][1]" },
            { "Portal_Grid_RowButton", ".//button[@title=[LABEL] or @aria-label=[LABEL] or normalize-space(.)=[LABEL] or .//i[@data-icon-name=[LABEL]]]" },
            { "Portal_Grid_GroupHeaderOfCell", "./ancestor::div[contains(concat(' ', normalize-space(@class), ' '), ' ms-GroupHeader ')][1]" },
            { "Portal_Grid_GroupOfHeader", "./ancestor::div[contains(concat(' ', normalize-space(@class), ' '), ' ms-GroupedList-group ')][1]" },
        };
    }
}
