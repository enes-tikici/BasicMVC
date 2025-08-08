using BasicMVC.Models;
using Microsoft.AspNetCore.Mvc;
using YourNamespace.Models;

namespace BasicMVC.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            var customer = new Customer
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com"
            };

            var viewModel = new CustomerViewModel
            {
                Customer = customer,
                WelcomeMessage = "Welcome to the customer page!"
            };

            return View(viewModel);
        }
    }
}
