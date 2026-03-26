using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ParabankAutomationTest.Pages
{
    internal class BillPayPage
    {
        private IWebDriver driver;

        public BillPayPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement linkBill => driver.FindElement(By.LinkText("Bill Pay"));
        IWebElement txtPayee => driver.FindElement(By.Name("payee.name"));
        IWebElement txtAccount => driver.FindElement(By.Name("payee.accountNumber"));
        IWebElement txtAmount => driver.FindElement(By.Name("amount"));
        IWebElement btnSubmit => driver.FindElement(By.CssSelector("input[value='Send Payment']"));

        public void Pay(string payee, string acc, string amount)
        {
            linkBill.Click();
            txtPayee.SendKeys(payee);
            txtAccount.SendKeys(acc);
            txtAmount.SendKeys(amount);
            btnSubmit.Click();
        }
    }
}
