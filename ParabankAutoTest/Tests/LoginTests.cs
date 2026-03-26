using NUnit.Framework;
using ParabankAutomationTest.Pages;
using ParabankAutomationTest.Utilities;
using ParabankAutoTest.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParabankAutomationTest.Tests
{
    internal class LoginTests : BaseTest
    {
        [Test]
        public void TC03_Login_Success()
        {
            var data = JsonHelper.ReadJson("TestData/login.json");

            LoginPage login = new LoginPage(driver);

            login.Login(
                data.valid.username.ToString(),
                data.valid.password.ToString()
                );

            Assert.That(driver.PageSource.Contains("Accounts Overview"), Is.True);
        }

        [Test]
        public void TC04_Login_WrongPassword()
        {
            var data = JsonHelper.ReadJson("TestData/login.json");

            LoginPage login = new LoginPage(driver);

            login.Login(
                data.wrongPassword.username.ToString(),
                data.wrongPassword.password.ToString()
                );

            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }

        [Test]
        public void TC05_Login_UserNotExist()
        {
            var data = JsonHelper.ReadJson("TestData/login.json");

            LoginPage login = new LoginPage(driver);

            login.Login(
                data.notExist.username.ToString(),
                data.notExist.password.ToString()
                );

            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }
    }
}
