using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;

namespace ParabankAutomationTest.Pages
{
    internal class FindTransactionPage
    {
        private IWebDriver driver;

        public FindTransactionPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        IWebElement linkFind => driver.FindElement(By.LinkText("Find Transactions"));
        IWebElement txtDate => driver.FindElement(By.Id("criteria.onDate"));
        IWebElement btnSearch => driver.FindElement(By.CssSelector("button[type='submit']"));

        public void SearchByDate(string date)
        {
            linkFind.Click();
            txtDate.SendKeys(date);
            btnSearch.Click();
        }
    }
}
