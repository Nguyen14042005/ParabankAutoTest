using NUnit.Framework;
using ParabankAutomationTest.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParabankAutomationTest.Utilities;
using ParabankAutoTest.Utilities;

namespace ParabankAutomationTest.Tests
{
    internal class FindTransactionTests : BaseTest
    {
        [Test]
        public void TC11_Find_ByDate()
        {
            var data = JsonHelper.ReadJson("TestData/find.json");

            LoginPage login = new LoginPage(driver);
            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            FindTransactionPage find = new FindTransactionPage(driver);
            find.SearchByDate(
                data.date.ToString()
                );

            Assert.That(driver.PageSource.Contains("Transaction Results"), Is.True);
        }
    }
}
