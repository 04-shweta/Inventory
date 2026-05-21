using Inventory.Repository.ProductTypeService;
using Inventory.ViewModel.ProductViewModel;
using Inventory.ViewModel.SalesViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Controllers
{
    public class ProductTypeController : Controller
    {
        public readonly IProductTypeRepo _ProductTypeRepo;
        public ProductTypeController(IProductTypeRepo productTypeRepo)
        {
            _ProductTypeRepo = productTypeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
        {
            var productTypes = await _ProductTypeRepo.GetAll(pageNumber, pageSize);
            return View(productTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductTypeListViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _ProductTypeRepo.Add(viewModel);
                //await _salesTypeService.AddByStoredProcedure(viewModel);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int productTypeId)
        {
            var productType = await _ProductTypeRepo.GetById(productTypeId);
            return View(productType);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ProductTypeListViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _ProductTypeRepo.Update(viewModel);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int productTypeId)
        {
            await _ProductTypeRepo.Delete(productTypeId);
            return RedirectToAction("Index");
        }
    }
}
