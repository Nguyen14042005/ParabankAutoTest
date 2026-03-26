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
    internal class BillPayTests : BaseTest
    {
        [Test]
        public void TC10_BillPay_EmptyPayee()
        {
            var data = JsonHelper.ReadJson("billpay.json");

            LoginPage login = new LoginPage(driver);
            login.Login(
                data.log.tk.ToString(),
                data.log.mk.ToString()
                );

            BillPayPage bill = new BillPayPage(driver);
            bill.Pay(
                data.invalid.payee.ToString(),
                data.valid.account.ToString(),
                data.valid.amount.ToString()
                );

            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }
    }
}
