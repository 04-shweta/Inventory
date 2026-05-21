using Inventory.Models;
using Inventory.ViewModel.BillViewModel;
using Inventory.ViewModel.CustomerViewModel;
using Inventory.ViewModel.InvoiceViewModel;
using Inventory.ViewModel.ProductViewModel;
using Inventory.ViewModel.SalesViewModel;

namespace Inventory.ViewModel.Mapping
{
    public static class Relationship
    {
        public static IEnumerable<CustomerTypeListViewModel> CustomerTypeModelToCustomerTypeListViewModel(this IEnumerable<CustomerType> customerTypeModel)
        {
            List<CustomerTypeListViewModel> list = new List<CustomerTypeListViewModel>();
            foreach (var customerTypeItem in customerTypeModel)
            {
                list.Add(new CustomerTypeListViewModel(customerTypeItem) );
            }
            return list;
        }

        public static IEnumerable<CustomerListViewModel> CustomerModelToCustomerListViewModel(this IEnumerable<Customer> customerModel)
        {
            List<CustomerListViewModel> list = new List<CustomerListViewModel>();
            foreach (var customerItem in customerModel)
            {
                list.Add(new CustomerListViewModel
                {
                    CustomerId = customerItem.CustomerId,
                    CustomerName = customerItem.CustomerName,
                    CustomerTypeId = customerItem.CustomerTypeId,
                    Address = customerItem.Address,
                    City = customerItem.City,
                    State = customerItem.State,
                    ZipCode = customerItem.ZipCode,
                    Phone = customerItem.Phone,
                    Email = customerItem.Email,
                    ContactPerson = customerItem.ContactPerson
                });
            }
            return list;
        }

        public static IEnumerable<BillTypeListViewModel> BillTypeModelToBillTypeListViewModel(this IEnumerable<BillType> billTypeModel)
        {
            List<BillTypeListViewModel> list = new List<BillTypeListViewModel>();
            foreach (var billTypeItem in billTypeModel)
            {
                list.Add(new BillTypeListViewModel(billTypeItem));
            }
            return list;
        }

        public static IEnumerable<BillListViewModel> BillModelToBillListViewModel(this IEnumerable<Bill> billModel)
        {
            List<BillListViewModel> list = new List<BillListViewModel>();
            foreach (var billItem in billModel)
            {
                list.Add(new BillListViewModel
                {
                    BillId = billItem.BillId,
                    BillTypeId = billItem.BillTypeId,
                    BillName = billItem.BillName,
                    BillDate = billItem.BillDate,
                    VendorInvoiceNumber = billItem.VendorInvoiceNumber
                });
            }
            return list;
        }

        public static IEnumerable<InvoiceTypeListViewModel> InvoiceTypeModelToInvoiceTypeListViewModel(this IEnumerable<InvoiceType> invoiceTypesModel)
        {
            List<InvoiceTypeListViewModel> list = new List<InvoiceTypeListViewModel>();
            foreach (var InvoiceTypeItem in invoiceTypesModel)
            {
                list.Add(new InvoiceTypeListViewModel(InvoiceTypeItem));
            }
            return list;
        }

        public static IEnumerable<InvoiceListViewModel> InvoiceListToInvoiceListViewModel(this IEnumerable<Invoice> invoices)
        {
            List<InvoiceListViewModel> list = new List<InvoiceListViewModel>();
            foreach (var InvoiceItem in invoices)
            {
                list.Add(new InvoiceListViewModel
                {
                    InvoiceId = InvoiceItem.InvoiceId,
                    InvoiceName = InvoiceItem.InvoiceName,
                    InvoiceDate = InvoiceItem.InvoiceDate,
                    InvoiceDueDate = InvoiceItem.InvoiceDueDate,
                    InvoiceTypeId = InvoiceItem.InvoiceTypeId,
                    ShipmentId = InvoiceItem.ShipmentId

                });
            }
            return list;
        }

        public static IEnumerable<ProductListViewModel> ProductListToProductListViewModel(this IEnumerable<Product> products)
        {
            List<ProductListViewModel> list = new List<ProductListViewModel>();
            foreach (var ProductItem in products)
            {
                list.Add(new ProductListViewModel
                {
                    ProductId = ProductItem.ProductId,
                    ProductCode = ProductItem.ProductCode,
                    ProductImage = ProductItem.ProductImage,
                    ProductName = ProductItem.ProductName,
                    ByingPrice = ProductItem.ByingPrice,
                    SellingPrice = ProductItem.SellingPrice,
                    Barcode = ProductItem.Barcode,
                    BranchId = ProductItem.BranchId,
                    CurrencyId = ProductItem.CurrencyId,
                    Description = ProductItem.Description,
                    MeasureUnitId = ProductItem.MeasureUnitId
                });
            }
            return list;
        }

        public static IEnumerable<ProductTypeListViewModel> ProductTypeToProductTypeListViewModel(this IEnumerable<ProductType> ProductTypes)
        {
            List<ProductTypeListViewModel> list = new List<ProductTypeListViewModel>();
            foreach (var ProductTypeTtem in ProductTypes)
            {
                list.Add(new ProductTypeListViewModel(ProductTypeTtem));
            }               
            return list;
        }

        public static IEnumerable<SalesTypeListViewModel> SalesTypeToSalesTypeListViewModel(this IEnumerable<SalesType> salesTypesModel)
        {
            List<SalesTypeListViewModel> list = new List<SalesTypeListViewModel>();
            foreach (var SalesTypeItem in salesTypesModel)
            {
                list.Add(new SalesTypeListViewModel(SalesTypeItem));
            }
            return list;
        }

        public static IEnumerable<InvoiceTypeListViewModel> InvoiceTypeToInvoiceTypeListViewModels(this IEnumerable<InvoiceType> InvoiceTypesModel)
        {
            List<InvoiceTypeListViewModel> list = new List<InvoiceTypeListViewModel>();
            foreach (var InvoiceTypeItem in InvoiceTypesModel)
            {
                list.Add(new InvoiceTypeListViewModel(InvoiceTypeItem));
            }
            return list;
        }

    }
}
