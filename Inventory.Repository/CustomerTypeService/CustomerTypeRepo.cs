using Inventory.Models;
using Inventory.Repository.CustomerTypeService;
using Inventory.Repository.Paging;
using Inventory.ViewModel.CustomerViewModel;
using Inventory.ViewModel.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repository.CustomerTypeService
{
    public class CustomerTypeRepo : ICustomerTypeRepo
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public CustomerTypeRepo(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<PaginatedList<CustomerTypeListViewModel>> GetAll(int pageNumber, int pageSize)
        {
            try
            {
                int excludeRecords = (pageNumber - 1) * pageSize;

                var modelList = await _applicationDbContext.CustomerTypes
                    .Skip(excludeRecords)
                    .Take(pageSize)
                    .ToListAsync();

                int totalCount = await _applicationDbContext.CustomerTypes.CountAsync();

                var customerTypes = modelList
                    .CustomerTypeModelToCustomerTypeListViewModel()
                    .ToList();

                return new PaginatedList<CustomerTypeListViewModel>
                (
                    customerTypes,
                    totalCount,
                    pageNumber,
                    pageSize
                );
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while fetching customer types.", ex);
            }
        }

        public async Task Add(CustomerTypeListViewModel viewModel)
        {
            var customerType = new CustomerType
            {

                CustomerTypeName = viewModel.CustomerTypeName,
                Description = viewModel.Description
            };
            await _applicationDbContext.CustomerTypes.AddAsync(customerType);
            await _applicationDbContext.SaveChangesAsync();
        }

        public async Task Update(CustomerTypeListViewModel viewModel)
        {
            var customerType = await _applicationDbContext.CustomerTypes.FindAsync(viewModel.CustomerTypeId);
            if (customerType != null)
            {
                customerType.CustomerTypeName = viewModel.CustomerTypeName;
                customerType.Description = viewModel.Description;
                await _applicationDbContext.SaveChangesAsync();
            }
        }

        public async Task<CustomerTypeListViewModel> GetById(int CustomerTypeId)
        {
            var customertype = await _applicationDbContext.CustomerTypes.FindAsync(CustomerTypeId);
            if (customertype != null)
            {
                return new CustomerTypeListViewModel(customertype);
            }
            throw new Exception("CustomerType not found");
        }

        public async Task Delete(int CustomerTypeId)
        {
            var customertype = await _applicationDbContext.CustomerTypes.FindAsync(CustomerTypeId);
            if (customertype != null)
            {
                _applicationDbContext.CustomerTypes.Remove(customertype);
                await _applicationDbContext.SaveChangesAsync();
            }
        }


    }
}
