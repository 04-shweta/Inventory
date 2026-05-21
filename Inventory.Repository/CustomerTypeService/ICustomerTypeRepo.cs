using Inventory.Repository.Paging;
using Inventory.ViewModel.CustomerViewModel;

namespace Inventory.Repository.CustomerTypeService
{
    public interface ICustomerTypeRepo
    {
        Task<PaginatedList<CustomerTypeListViewModel>> GetAll(int pageNumber, int pageSize);

        Task Add(CustomerTypeListViewModel viewModel);

        Task Update(CustomerTypeListViewModel viewModel);

        Task<CustomerTypeListViewModel> GetById(int CustomerTypeId);

        Task Delete(int customerTypeId);
    }
}
