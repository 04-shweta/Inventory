using Inventory.Models;
using System.ComponentModel.DataAnnotations;

namespace Inventory.ViewModel.ProductViewModel
{
    public class ProductTypeListViewModel
    {
        public int ProductTypeId { get; set; }

        [Required]
        public string ProductTypeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public ProductTypeListViewModel()
        {
            
        }

        public ProductTypeListViewModel(ProductType productType)
        {
            ProductTypeName = productType.ProductTypeName;
            ProductTypeId = productType.ProductTypeId;
            Description = productType.Description;
        }
    }
}
