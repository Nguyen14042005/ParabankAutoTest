using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using ParabankAutomationTest.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParabankAutomationTest.Pages
{
    public class RegisterPage
    {
        private IWebDriver driver;

        public RegisterPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        // ===== LOCATOR =====
        private By linkRegister = By.LinkText("Register");

        private By txtFirst = By.Id("customer.firstName");
        private By txtLast = By.Id("customer.lastName");
        private By txtAddress = By.Id("customer.address.street");
        private By txtCity = By.Id("customer.address.city");
        private By txtState = By.Id("customer.address.state");
        private By txtZip = By.Id("customer.address.zipCode");
        private By txtPhone = By.Id("customer.phoneNumber");
        private By txtSSN = By.Id("customer.ssn");

        private By txtUser = By.Id("customer.username");
        private By txtPass = By.Id("customer.password");
        private By txtConfirm = By.Id("repeatedPassword");

        private By btnSubmit = By.CssSelector("input[value='Register']");

        // ===== ACTION =====
        public void Register(
            string first, string last, string address,
            string city, string state, string zip,
            string phone, string ssn, string user, string pass, string confirm)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // click vào Register
            wait.Until(d => d.FindElement(linkRegister)).Click();

            // điền form
            wait.Until(d => d.FindElement(txtFirst)).SendKeys(first);
            driver.FindElement(txtLast).SendKeys(last);
            driver.FindElement(txtAddress).SendKeys(address);
            driver.FindElement(txtCity).SendKeys(city);
            driver.FindElement(txtState).SendKeys(state);
            driver.FindElement(txtZip).SendKeys(zip);
            driver.FindElement(txtPhone).SendKeys(phone);
            driver.FindElement(txtSSN).SendKeys(ssn);

            driver.FindElement(txtUser).SendKeys(user);
            driver.FindElement(txtPass).SendKeys(pass);
            driver.FindElement(txtConfirm).SendKeys(confirm);

            driver.FindElement(btnSubmit).Click();
        }
    }
}
