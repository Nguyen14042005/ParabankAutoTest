using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using ParabankAutomationTest.Utilities;
using ParabankAutomationTest.Pages;
using ParabankAutoTest.Utilities;

namespace ParabankAutomationTest.Tests
{
    internal class AccountTests : BaseTest
    {
        [Test]
        public void TC06_ViewAccounts()
        {
            var data = JsonHelper.ReadJson("TestData/account.json");

            LoginPage login = new LoginPage(driver);

            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            Assert.That(driver.PageSource.Contains("Accounts Overview"), Is.True);
        }

        [Test]
        public void TC07_ViewAccountDetail()
        {
            var data = JsonHelper.ReadJson("TestData/account.json");

            LoginPage login = new LoginPage(driver);

            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            AccountPage page = new AccountPage(driver);
            page.ClickAccount("13788"); //Account sẽ tự động thay đổi

            Assert.That(driver.PageSource.Contains("Account Details"), Is.True);
        }
    }
}
