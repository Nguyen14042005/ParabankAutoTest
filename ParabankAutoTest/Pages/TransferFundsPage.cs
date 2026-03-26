using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParabankAutomationTest.Pages
{
    internal class TransferFundsPage
    {
        private IWebDriver driver;

        public TransferFundsPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement linkTransfer => driver.FindElement(By.LinkText("Transfer Funds"));
        IWebElement txtAmount => driver.FindElement(By.Id("amount"));
        IWebElement btnTransfer => driver.FindElement(By.CssSelector("input[type='submit']"));

        public void Transfer(string amount)
        {
            linkTransfer.Click();
            txtAmount.SendKeys(amount);
            btnTransfer.Click();
        }
    }
}
