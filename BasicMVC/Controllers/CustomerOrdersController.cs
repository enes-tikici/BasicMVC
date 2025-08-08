using BasicMVC.Models;
using Microsoft.AspNetCore.Mvc;
using YourNamespace.Models;

namespace BasicMVC.Controllers
{
    public class CustomerOrdersController : Controller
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

            List<Order> orders= new List<Order>
            {
                new Order { Id = 1, ProductName = "Laptop", Quantity = 1, Price = 999.99M },
                new Order { Id = 2, ProductName = "Smartphone", Quantity = 2, Price = 499.99M }
            };

            CustomerOrderViewModel viewModel = new CustomerOrderViewModel();

            viewModel.Customer = customer;
            viewModel.Orders = orders;

            return View(viewModel);

        }
    }
}
