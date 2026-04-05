using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.Purchase.SupplierPayment;
using Microsoft.AspNetCore.Mvc;
using Resources;
using Shared.DTOs.Purchase.SupplierPayments;
using Ui.Areas.Client.Controllers.Base;
using Ui.Areas.Dashboard.ViewModels.Purchase.SupplierPayment;

namespace Ui.Areas.Dashboard.Controllers.Purchase.SupplierPayment
{
    [Area("Dashboard")]
    public class SupplierPaymentsController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ISupplierPaymentService _supplierPaymentVoucherService;
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;
        public SupplierPaymentsController(
            Serilog.ILogger logger,
            ISupplierService supplierService,
            IChartOfAccountService chartOfAccountService,
            ISupplierPaymentService supplierPaymentVoucherService,
            IVwSupplierPaymentDetailService vwSupplierPaymentDetailService)
            : base(logger)
        {
            _supplierService = supplierService;
            _chartOfAccountService = chartOfAccountService;
            _supplierPaymentVoucherService = supplierPaymentVoucherService;
            _vwSupplierPaymentDetailService = vwSupplierPaymentDetailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Create()
        {
            SupplierPaymentFormViewModel viewModel = new SupplierPaymentFormViewModel();
            viewModel.Suppliers = await _supplierService.GetAllAsync();
            viewModel.Accounts = await _chartOfAccountService.GetAllAsync();
            return View(viewModel);
        }

        public async Task<IActionResult> View(Guid id)
        {
            var dtos = await _vwSupplierPaymentDetailService.GetByPaymentIdAsync(id);
            return View(dtos);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SupplierPaymentFormViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;

                viewModel.Suppliers = await _supplierService.GetAllAsync();
                viewModel.Accounts = await _chartOfAccountService.GetAllAsync();

                return View(nameof(Create), viewModel);
            }

            try
            {
                var result = await _supplierPaymentVoucherService.CreateAsync(viewModel.SupplierPayment);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect($"~/Dashboard/SupplierPayments/Index");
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

            viewModel.Suppliers = await _supplierService.GetAllAsync();
            viewModel.Accounts = await _chartOfAccountService.GetAllAsync();

            return View(nameof(Create), viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaySingleInvoice([Bind(Prefix = "SupplierPaymentVoucher")] SupplierPaymentDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                var viewModel = new SupplierPaymentFormViewModel
                {
                    SupplierPayment = dto,
                    Suppliers = await _supplierService.GetAllAsync(),
                    Accounts = await _chartOfAccountService.GetAllAsync()
                };
                return View(nameof(Create), viewModel);
            }

            try
            {
                var result = await _supplierPaymentVoucherService.CreateAsync(dto);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect($"~/Dashboard/PurchaseInvoices/View?id={dto.PurchaseInvoiceIds.FirstOrDefault()}");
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

            var retryForm = new SupplierPaymentFormViewModel
            {
                SupplierPayment = dto,
                Suppliers = await _supplierService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };
            return Redirect($"~/Dashboard/PurchaseInvoices/View?id={dto.PurchaseInvoiceIds.FirstOrDefault()}");
        }
    }
}
