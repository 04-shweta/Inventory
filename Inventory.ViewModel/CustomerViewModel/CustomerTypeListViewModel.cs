using Inventory.Models;
using System.ComponentModel.DataAnnotations;

namespace Inventory.ViewModel.CustomerViewModel
{
    public class CustomerTypeListViewModel
    {
        public int CustomerTypeId { get; set; }

        [Required]
        public string CustomerTypeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public CustomerTypeListViewModel()
        {
            
        }
        public CustomerTypeListViewModel(CustomerType customerType)
        {
            CustomerTypeId = customerType.CustomerTypeId;
            CustomerTypeName = customerType.CustomerTypeName;
            Description = customerType.Description;
        }
    }
}
