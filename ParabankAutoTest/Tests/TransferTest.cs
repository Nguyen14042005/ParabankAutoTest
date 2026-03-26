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
    internal class TransferTests : BaseTest
    {
        [Test]
        public void TC08_Transfer_Success()
        {
            var data = JsonHelper.ReadJson("TestData/Transfer.json");

            LoginPage login = new LoginPage(driver);
            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            TransferFundsPage transfer = new TransferFundsPage(driver);
            transfer.Transfer(
                data.valid.amount.ToString()
                );

            Assert.That(driver.PageSource.Contains("Transfer Complete"), Is.True);
        }

        [Test]
        public void TC09_Transfer_Zero()
        {
            var data = JsonHelper.ReadJson("TestData/Transfer.json");

            LoginPage login = new LoginPage(driver);
            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            TransferFundsPage transfer = new TransferFundsPage(driver);
            transfer.Transfer(
                data.zero.amount.ToString()
                );

            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }
    }
}
