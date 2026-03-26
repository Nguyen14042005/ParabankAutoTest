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
    public class RegisterTests : BaseTest
    {
        [Test]
        public void TC01_Register_Success()
        {
            var data = JsonHelper.ReadJson("TestData/register.json");

            RegisterPage page = new RegisterPage(driver);

            page.Register(
                data.valid.firstName.ToString(),
                data.valid.lastName.ToString(),
                data.valid.address.ToString(),
                data.valid.city.ToString(),
                data.valid.state.ToString(),
                data.valid.zip.ToString(),
                data.valid.phone.ToString(),
                data.valid.ssn.ToString(),
                data.valid.username.ToString(),
                data.valid.password.ToString(),
                data.valid.confirm.ToString()
            );

            Assert.That(driver.PageSource.Contains("Welcome"), Is.True);
        }

        [Test]
        public void TC02_Register_Fail()
        {
            var data = JsonHelper.ReadJson("TestData/register.json");

            RegisterPage page = new RegisterPage(driver);

            page.Register(
                data.invalidConfirm.firstName.ToString(),
                data.invalidConfirm.lastName.ToString(),
                data.invalidConfirm.address.ToString(),
                data.invalidConfirm.city.ToString(),
                data.invalidConfirm.state.ToString(),
                data.invalidConfirm.zip.ToString(),
                data.invalidConfirm.phone.ToString(),
                data.invalidConfirm.ssn.ToString(),
                data.invalidConfirm.username.ToString(),
                data.invalidConfirm.password.ToString(),
                data.invalidConfirm.confirm.ToString()
            ); 

            Assert.That(driver.PageSource.Contains("error"), Is.True);
        }
    }
}
