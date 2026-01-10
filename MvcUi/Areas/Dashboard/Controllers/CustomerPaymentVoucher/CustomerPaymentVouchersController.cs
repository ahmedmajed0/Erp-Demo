using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Services.Supplier;
using BL.Services.SupplierPaymentVoucher;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.CustomerPaymentVoucher;
using Shared.DTOs.SupplierPaymentVoucher;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.CustomerPaymentVoucher
{
    [Area("Dashboard")]
    public class CustomerPaymentVouchersController : DashboardController
    {
        private readonly ICustomerService _customerService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ICustomerPaymentVoucherService _customerPaymentVoucherService;
        private readonly IVwCustomerPaymentDetailService _vwCustomerPaymentDetailService;
        public CustomerPaymentVouchersController(
            Serilog.ILogger logger,
            ICustomerService customerService,
            IChartOfAccountService chartOfAccountService,
            ICustomerPaymentVoucherService customerPaymentVoucherService,
            IVwCustomerPaymentDetailService vwCustomerPaymentDetailService)
            : base(logger)
        {
            _customerService = customerService;
            _chartOfAccountService = chartOfAccountService;
            _customerPaymentVoucherService = customerPaymentVoucherService;
            _vwCustomerPaymentDetailService = vwCustomerPaymentDetailService;
        }

        public async Task<IActionResult> Create()
        {
            CustomerPaymentVoucherForm dto = new CustomerPaymentVoucherForm();
            dto.Customers = await _customerService.GetAllAsync();
            dto.Accounts = await _chartOfAccountService.GetAllAsync();
            dto.CustomerPaymentVoucher.ReferenceCode = await _customerPaymentVoucherService.GenerateNextReferenceCodeAsync();
            return View(dto);
        }

        public async Task<IActionResult> Preview(Guid id)
        {
            var dtos = await _vwCustomerPaymentDetailService.GetByVoucherIdAsync(id);
            return View(dtos);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CustomerPaymentVoucherForm dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;

                dto.Customers = await _customerService.GetAllAsync();
                dto.Accounts = await _chartOfAccountService.GetAllAsync();

                return View(nameof(Create), dto);
            }

            try
            {
                var result = await _customerPaymentVoucherService.CreateAsync(dto.CustomerPaymentVoucher);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect($"~/Dashboard/CustomerPaymentVouchers/Index");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            dto.Customers = await _customerService.GetAllAsync();
            dto.Accounts = await _chartOfAccountService.GetAllAsync();

            return View(nameof(Create), dto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaySingleInvoice([Bind(Prefix = "CustomerPaymentVoucher")] CustomerPaymentVoucherDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                var form = new CustomerPaymentVoucherForm
                {
                    CustomerPaymentVoucher = dto,
                    Customers = await _customerService.GetAllAsync(),
                    Accounts = await _chartOfAccountService.GetAllAsync()
                };
                return Redirect($"~/Dashboard/SalesInvoices/View?id={dto.SalesInvoiceIds.FirstOrDefault()}");
            }

            try
            {
                var result = await _customerPaymentVoucherService.CreateAsync(dto);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect($"~/Dashboard/SalesInvoices/View?id={dto.SalesInvoiceIds.FirstOrDefault()}");
                }
                else
                {
                    TempData["ErrorMessage"] = result.Message ?? NotifiAndAlertsResources.SaveFailed;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = NotifiAndAlertsResources.SaveFailed;
            }

            var retryForm = new CustomerPaymentVoucherForm
            {
                CustomerPaymentVoucher = dto,
                Customers = await _customerService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };
            return Redirect($"~/Dashboard/SalesInvoices/View?id={dto.SalesInvoiceIds.FirstOrDefault()}");
        }
    }
}
