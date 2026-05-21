using Inventory.Repository.CustomerTypeService;
using Inventory.ViewModel.CustomerViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers
{
    public class CustomerTypeController : Controller
    {
        public readonly ICustomerTypeRepo _customerTypeRepo;

        public CustomerTypeController(ICustomerTypeRepo customerTypeRepo)
        {
            _customerTypeRepo = customerTypeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
        {
            var customerTypes = await _customerTypeRepo.GetAll(pageNumber, pageSize);
            return View(customerTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CustomerTypeListViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _customerTypeRepo.Add(viewModel);
                //await _salesTypeService.AddByStoredProcedure(viewModel);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int customerTypeId)
        {
            var customerType = await _customerTypeRepo.GetById(customerTypeId);
            return View(customerType);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CustomerTypeListViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _customerTypeRepo.Update(viewModel);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int customerTypeId)
        {
            await _customerTypeRepo.Delete(customerTypeId);
            return RedirectToAction("Index");
        }
    }
}
