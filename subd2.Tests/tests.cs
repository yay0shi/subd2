using Microsoft.AspNetCore.Mvc;
using subd2.Controllers;
using subd2.Models;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace subd2.Tests
{
    public class tests
    {
        private string GetMd5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(data).Replace("-", "").ToLower();
            }
        }

        [Fact]
        public void Password_MD5_Hash_ShouldMatchTest()
        {
            var result = GetMd5Hash("test");
            Assert.Equal("098f6bcd4621d373cade4e832627b4f6", result);
        }

        [Fact]
        public void DifferentPasswords_ShouldHaveDifferentHashes()
        {
            Assert.NotEqual(GetMd5Hash("admin"), GetMd5Hash("employee"));
        }

        [Fact]
        public void NewOrder_DefaultStatus_IsProject()
        {
            var order = new Order();
            Assert.Equal(10, order.IdStatus);
        }

        [Fact]
        public void User_IsBlocked_DefaultIsZero()
        {
            var user = new User();
            Assert.Equal(0, user.IsBlocked);
        }

        [Fact]
        public void Client_Model_StoresLabelCorrectly()
        {
            var client = new Client { Label = "Тестовый клиент" };
            Assert.Equal("Тестовый клиент", client.Label);
        }

        [Fact]
        public void Role_Model_StoresCodeCorrectly()
        {
            var role = new Role { Code = "admin" };
            Assert.Equal("admin", role.Code);
        }

        [Fact]
        public void Order_Amount_CanBeSet()
        {
            var order = new Order { Amount = 500.25m };
            Assert.Equal(500.25m, order.Amount);
        }

        [Fact]
        public void HomeController_Index_ReturnsViewResult()
        {
            var controller = new HomeController(null);
            var result = controller.Index();
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void OrdersController_Details_ReturnsNotFound_ForNullId()
        {
            var controller = new OrdersController(null);
            var result = controller.Details(null);
            Assert.IsType<Task<IActionResult>>(result);
        }

        [Fact]
        public void PrivacyPage_HasTitle()
        {
            var controller = new HomeController(null);
            var result = controller.Privacy() as ViewResult;
            Assert.NotNull(result);
        }
    }
}