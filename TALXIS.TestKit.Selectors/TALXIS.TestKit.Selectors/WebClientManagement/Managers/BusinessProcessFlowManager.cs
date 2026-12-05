using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TALXIS.TestKit.Selectors.DTO;
using TALXIS.TestKit.Selectors.DTO.Locators;
using TALXIS.TestKit.Selectors.Browser;
using TALXIS.TestKit.Selectors.WebClientManagement.Helpers;

namespace TALXIS.TestKit.Selectors.WebClientManagement
{
    public class BusinessProcessFlowManager
    {
        public WebClient Client { get; }

        public BusinessProcessFlowManager(WebClient client)
        {
            Client = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <summary>
        /// Sets the value of a picklist.
        /// </summary>
        /// <param name="option">The option you want to set.</param>
        /// <example>xrmBrowser.BusinessProcessFlow.SetValue(new OptionSet { Name = "preferredcontactmethodcode", Value = "Email" });</example>
        public BrowserCommandResult<bool> BPFSetValue(OptionSet option)
        {
            return SetValueHelper.SetOptionSetValue(Client, option, FormContextType.BusinessProcessFlow);
        }

        /// <summary>
        /// Sets the value of a Boolean Item.
        /// </summary>
        /// <param name="option">The option you want to set.</param>
        /// <example>xrmBrowser.BusinessProcessFlow.SetValue(new BooleanItem { Name = "preferredcontactmethodcode"});</example>
        public BrowserCommandResult<bool> BPFSetValue(BooleanItem option)
        {
            return SetValueHelper.SetBooleanValue(Client, option, FormContextType.BusinessProcessFlow);
        }

        /// <summary>
        /// Sets the value of a Date Field.
        /// </summary>
        /// <param name="field">The field id or name.</param>
        /// <param name="date">DateTime value.</param>
        /// <param name="format">DateTime format</param>
        /// <example> xrmBrowser.BusinessProcessFlow.SetValue("birthdate", DateTime.Parse("11/1/1980"));</example>
        public BrowserCommandResult<bool> BPFSetValue(string field, DateTime date, string format = "MM dd yyyy")
        {
            return Client.Execute(Client.GetOptions($"Set BPF Value: {field}"), driver =>
            {
                var dateFieldXPath = BusinessProcessFlowElementsLocators.DateTimeFieldContainer( field);

                if (driver.HasElement(dateFieldXPath))
                {
                    var fieldElement = driver.ClickWhenAvailable(dateFieldXPath);

                    if (fieldElement.GetAttribute("value").Length > 0)
                    {
                        //fieldElement.Click();
                        //fieldElement.SendKeys(date.ToString(format));
                        //fieldElement.SendKeys(Keys.Enter);

                        fieldElement.Click();
                        Client.ThinkTime(250);
                        fieldElement.Click();
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(date.ToString(format), true);
                        Client.ThinkTime(500);
                        fieldElement.SendKeys(Keys.Tab);
                        Client.ThinkTime(250);
                    }
                    else
                    {
                        fieldElement.Click();
                        Client.ThinkTime(250);
                        fieldElement.Click();
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Backspace);
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(date.ToString(format));
                        Client.ThinkTime(250);
                        fieldElement.SendKeys(Keys.Tab);
                        Client.ThinkTime(250);
                    }
                }
                else
                    throw new InvalidOperationException($"Field: {field} Does not exist");

                return true;
            });
        }

        internal BrowserCommandResult<bool> BPFClose(string stageName, int thinkTime = Constants.DefaultThinkTime)
        {
            return Client.Execute(Client.GetOptions($"Close BPF: {stageName}"), driver =>
            {
                //Click the BPF Stage
                SelectStage(stageName, 0);
                driver.WaitForTransaction();

                //Pin the Stage
                if (driver.HasElement(BusinessProcessFlowElementsLocators.CloseStageButton))
                    driver.FindElement(BusinessProcessFlowElementsLocators.CloseStageButton).Click(true);
                else
                    throw new NotFoundException($"Close button for stage {stageName} not found.");

                driver.WaitForTransaction();
                return true;
            });
        }

        internal BrowserCommandResult<Field> BPFGetField(string field)
        {
            return Client.Execute(Client.GetOptions($"Get Field"), driver =>
            {

                // Initialize the Business Process Flow context
                var formContext = driver.WaitUntilAvailable(BusinessProcessFlowElementsLocators.BusinessProcessFlowFormContext);
                var fieldElement = formContext.WaitUntilAvailable(By.XPath(AppElements.Xpath[AppReference.BusinessProcessFlow.FieldSectionItemContainer].Replace("[NAME]", field)));
                Field returnField = new Field(fieldElement);
                returnField.Name = field;

                IWebElement fieldLabel = null;

                fieldLabel = fieldElement.FindElement(BusinessProcessFlowElementsLocators.TextFieldLabel( field));

                if (fieldLabel != null)
                {
                    returnField.Label = fieldLabel.Text;
                }

                return returnField;
            });
        }

        internal BrowserCommandResult<bool> BPFPin(string stageName, int thinkTime = Constants.DefaultThinkTime)
        {
            return Client.Execute(Client.GetOptions($"Pin BPF: {stageName}"), driver =>
            {
                //Click the BPF Stage
                SelectStage(stageName, 0);
                driver.WaitForTransaction();

                //Pin the Stage
                if (driver.HasElement(BusinessProcessFlowElementsLocators.PinStageButton))
                    driver.FindElement(BusinessProcessFlowElementsLocators.PinStageButton).Click();
                else
                    throw new NotFoundException($"Pin button for stage {stageName} not found.");

                driver.WaitForTransaction();
                return true;
            });
        }

        /// <summary>
        /// Set Value
        /// </summary>
        /// <param name="field">The field</param>
        /// <param name="value">The value</param>
        /// <example>xrmApp.BusinessProcessFlow.SetValue("firstname", "Test");</example>
        internal BrowserCommandResult<bool> BPFSetValue(string field, string value)
        {
            return SetValueHelper.SetTextFieldValue(Client, field, value, FormContextType.BusinessProcessFlow);
        }

        /// <summary>
        /// Gets the value a text, number, currency or date field shows on the business process flow.
        /// </summary>
        internal BrowserCommandResult<string> GetValue(string field) =>
            Client.Execute(Client.GetOptions($"Get BPF Value: {field}"), driver =>
            {
                var (container, logicalName) = OpenField(driver, field);
                return EntityManager.GetTextValue(driver, container, logicalName);
            });

        /// <summary>
        /// Gets the value a lookup shows on the business process flow.
        /// </summary>
        internal BrowserCommandResult<string> GetValue(LookupItem control) =>
            Client.Execute(Client.GetOptions($"Get BPF Lookup Value: {control.Name}"), driver =>
            {
                var (container, logicalName) = OpenField(driver, control.Name);
                return EntityManager.TryGetValue(container, new LookupItem { Name = logicalName });
            });

        /// <summary>
        /// Gets the value a choice shows on the business process flow.
        /// </summary>
        internal BrowserCommandResult<string> GetValue(OptionSet control) =>
            Client.Execute(Client.GetOptions($"Get BPF OptionSet Value: {control.Name}"), driver =>
            {
                var (container, logicalName) = OpenField(driver, control.Name);
                return EntityManager.TryGetValue(container, new OptionSet { Name = logicalName });
            });

        /// <summary>
        /// Gets the value a two-option field shows on the business process flow.
        /// </summary>
        internal BrowserCommandResult<bool> GetValue(BooleanItem option) =>
            Client.Execute(Client.GetOptions($"Get BPF BooleanItem Value: {option.Name}"), driver =>
            {
                var (container, logicalName) = OpenField(driver, option.Name);
                return EntityManager.GetBooleanValue(driver, container, new BooleanItem { Name = logicalName });
            });

        /// <summary>
        /// Gets the logical name of a field on the business process flow from its logical name or its label.
        /// </summary>
        internal BrowserCommandResult<string> GetFieldLogicalName(string field) =>
            Client.Execute(Client.GetOptions($"Get BPF Field Logical Name: {field}"), driver => FindField(driver, field).LogicalName);

        internal BrowserCommandResult<bool> NextStage(string stageName, Field businessProcessFlowField = null, int thinkTime = Constants.DefaultThinkTime)
        {
            Client.ThinkTime(thinkTime);

            return Client.Execute(Client.GetOptions($"Next Stage"), driver =>
            {
                var flyout = OpenStage(driver, stageName);

                //If there's a field to enter, fill it out
                if (businessProcessFlowField != null)
                {
                    var bpfField = flyout.FindElement(BusinessProcessFlowElementsLocators.BusinessProcessFlowFieldName(businessProcessFlowField.Name));
                    bpfField.Click();
                    for (int i = 0; i < businessProcessFlowField.Value.Length; i++)
                    {
                        bpfField.SendKeys(businessProcessFlowField.Value.Substring(i, 1));
                    }
                }

                var activeStage = GetActiveStageName(driver);
                driver.ClickWhenAvailable(BusinessProcessFlowElementsLocators.NextStageButton, StageTimeout,
                    $"The '{stageName}' stage has no Next Stage button: it is not the active stage, or it is the last one.");
                driver.WaitForTransaction();

                WaitForActiveStage(driver, name => name != activeStage,
                    $"The business process flow stayed in the '{activeStage}' stage after Next Stage (is a required field empty?).");

                return true;
            });
        }

        internal BrowserCommandResult<bool> SelectStage(string stageName, int thinkTime = Constants.DefaultThinkTime)
        {
            return Client.Execute(Client.GetOptions($"Select Stage: {stageName}"), driver =>
            {
                OpenStage(driver, stageName);
                return true;
            });
        }

        internal BrowserCommandResult<bool> SetActive(string stageName = "", int thinkTime = Constants.DefaultThinkTime)
        {
            Client.ThinkTime(thinkTime);

            return Client.Execute(Client.GetOptions($"Set Active Stage: {stageName}"), driver =>
            {
                // Without a name: the stage whose flyout is open.
                if (String.IsNullOrEmpty(stageName))
                {
                    if (!driver.HasElement(BusinessProcessFlowElementsLocators.StageFlyout))
                        throw new InvalidOperationException("No stage of the business process flow is open to set as active.");

                    stageName = driver.FindElement(BusinessProcessFlowElementsLocators.SelectedStageButton).GetAttribute("aria-label").Trim();
                }
                else
                {
                    OpenStage(driver, stageName);
                }

                driver.ClickWhenAvailable(BusinessProcessFlowElementsLocators.SetActiveButton, StageTimeout,
                    $"The '{stageName}' stage has no Set Active button: it is already active, or it has not been reached yet.");
                driver.WaitForTransaction();

                WaitForActiveStage(driver, name => name == stageName,
                    $"The '{stageName}' stage did not become the active stage of the business process flow.");

                return true;
            });
        }

        internal BrowserCommandResult<string> GetActiveStage()
        {
            return Client.Execute(Client.GetOptions("Get Active Stage"), driver => GetActiveStageName(driver));
        }

        // How long a stage, its flyout or its buttons may take to show, and the active stage to change.
        private static readonly TimeSpan StageTimeout = TimeSpan.FromSeconds(10);

        // Opens the stage's flyout (a click on an open stage would close it) and returns the flyout.
        private static IWebElement OpenStage(IWebDriver driver, string stageName)
        {
            var stageButton = BusinessProcessFlowElementsLocators.StageButton(stageName);
            var stage = driver.WaitUntilAvailable(stageButton, StageTimeout,
                $"The business process flow has no stage '{stageName}'.");

            // The header renders its stages before they take clicks: wait until the stage is clickable.
            if (stage.GetAttribute("aria-expanded") != "true")
                driver.ClickWhenAvailable(stageButton, StageTimeout, $"The '{stageName}' stage of the business process flow cannot be clicked.");

            var flyout = driver.WaitUntilAvailable(BusinessProcessFlowElementsLocators.StageFlyout, StageTimeout,
                $"The '{stageName}' stage of the business process flow did not open.");
            driver.WaitForTransaction();
            return flyout;
        }

        // The stage on the record's path through the process that has a step for the field (by logical name or label):
        // [stage, logical name]. Stages on branches the record does not take are not shown.
        private const string FindFieldScript = @"
            var field = arguments[0];
            var process = Xrm.Page.data.process;
            var stages = process && process.getActiveProcess() ? process.getActivePath().get() : [];
            for (var i = 0; i < stages.length; i++) {
                var step = stages[i].getSteps().get().find(function (s) { return s.getAttribute() === field || s.getName() === field; });
                if (step) { return [stages[i].getName(), step.getAttribute()]; }
            }
            return null;";

        private static (string Stage, string LogicalName) FindField(IWebDriver driver, string field)
        {
            if (!(driver.ExecuteScript(FindFieldScript, field) is IReadOnlyCollection<object> found))
                throw new InvalidOperationException($"The business process flow has no field '{field}'.");

            var values = found.Cast<string>().ToArray();
            return (values[0], values[1]);
        }

        /// <summary>
        /// Opens the stage that holds a field (by logical name or label) and returns the field's container in the stage's
        /// flyout and its logical name: a stage renders its fields only while it is open, and the form body can show the
        /// same columns.
        /// </summary>
        internal static (IWebElement Container, string LogicalName) OpenField(IWebDriver driver, string field)
        {
            var (stage, logicalName) = FindField(driver, field);
            OpenStage(driver, stage);
            var container = driver.WaitUntilAvailable(BusinessProcessFlowElementsLocators.FieldContainer(logicalName), StageTimeout,
                $"The '{stage}' stage of the business process flow does not show the '{field}' field.");
            return (container, logicalName);
        }

        private static string GetActiveStageName(IWebDriver driver) =>
            driver.ExecuteScript("var process = Xrm.Page.data && Xrm.Page.data.process; var stage = process && process.getActiveStage(); return stage ? stage.getName() : null;") as string;

        private static void WaitForActiveStage(IWebDriver driver, Func<string, bool> condition, string failureMessage)
        {
            try
            {
                new WebDriverWait(driver, StageTimeout).Until(d => condition(GetActiveStageName(d)));
            }
            catch (WebDriverTimeoutException)
            {
                throw new InvalidOperationException(failureMessage);
            }
        }
    }
}