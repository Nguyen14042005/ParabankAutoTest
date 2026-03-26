using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ParabankAutomationTest.Pages
{
    internal class AccountPage
    {
        private IWebDriver driver;

        public AccountPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        public void ClickAccount(string acc)
        {
            driver.FindElement(By.LinkText(acc)).Click();
        }
    }
}
