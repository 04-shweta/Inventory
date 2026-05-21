using Inventory.Repository.Paging;
using Inventory.ViewModel.ProductViewModel;
using Inventory.ViewModel.SalesViewModel;


namespace Inventory.Repository.ProductTypeService
{
    public interface IProductTypeRepo
    {
        Task<PaginatedList<ProductTypeListViewModel>> GetAll(int pageNumber, int pageSize);
        Task Add(ProductTypeListViewModel viewModel);
        Task Update(ProductTypeListViewModel viewModel);
        Task<ProductTypeListViewModel> GetById(int ProductTypeId);
        Task Delete(int ProductTypeId);
    }
}
