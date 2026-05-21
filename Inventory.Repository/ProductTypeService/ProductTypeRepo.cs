using Inventory.Models;
using Inventory.Repository.Paging;
using Inventory.ViewModel.Mapping;
using Inventory.ViewModel.ProductViewModel;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repository.ProductTypeService
{
    public class ProductTypeRepo : IProductTypeRepo
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public ProductTypeRepo(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public async Task<PaginatedList<ProductTypeListViewModel>> GetAll(int pageNumber, int pageSize)
        {
            try
            {
                int excludeRecords = (pageNumber - 1) * pageSize;

                var modelList = await _applicationDbContext.ProductTypes
                    .Skip(excludeRecords)
                    .Take(pageSize)
                    .ToListAsync();

                int totalCount = await _applicationDbContext.ProductTypes.CountAsync();

                var productTypes = modelList
                    .ProductTypeToProductTypeListViewModel()
                    .ToList();

                return new PaginatedList<ProductTypeListViewModel>
                (
                    productTypes,
                    totalCount,
                    pageNumber,
                    pageSize
                );
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching Product types.", ex);
            }
        }

        public async Task Add(ProductTypeListViewModel viewModel)
        {
            var productType = new ProductType
            {

                ProductTypeName = viewModel.ProductTypeName,
                Description = viewModel.Description
            };
            await _applicationDbContext.ProductTypes.AddAsync(productType);
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task Update(ProductTypeListViewModel viewModel)
        {
            var producttype = await _applicationDbContext.ProductTypes.FindAsync(viewModel.ProductTypeId);
            if (producttype != null)
            {
                producttype.ProductTypeName = viewModel.ProductTypeName;
                producttype.Description = viewModel.Description;
                await _applicationDbContext.SaveChangesAsync();
            }
        }

        public async Task<ProductTypeListViewModel> GetById(int ProductTypeId)
        {
            var producttype = await _applicationDbContext.ProductTypes.FindAsync(ProductTypeId);
            if (producttype != null)
            {
                return new ProductTypeListViewModel(producttype);
            }
            throw new Exception("ProductType not found");
        }

        public async Task Delete(int ProductTypeId)
        {
            var producttype = await _applicationDbContext.ProductTypes.FindAsync(ProductTypeId);
            if (producttype != null)
            {
                _applicationDbContext.ProductTypes.Remove(producttype);
                await _applicationDbContext.SaveChangesAsync();
            }
        }

    }
}
