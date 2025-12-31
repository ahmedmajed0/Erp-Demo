using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using Common.Enumerations.Payment;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Resources;
using Shared.DTOs.Supplier;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ui.Areas.Client.Controllers.Base;

namespace Ui.Areas.Dashboard.Controllers.SupplierPaymentVoucher
{
    [Area("Dashboard")]
    public class SupplierPaymentVouchersController : DashboardController
    {
        private readonly ISupplierService _supplierService;
        private readonly IChartOfAccountService _chartOfAccountService;
        private readonly ISupplierPaymentVoucherService _supplierPaymentVoucherService;
        private readonly IVwSupplierPaymentDetailService _vwSupplierPaymentDetailService;
        public SupplierPaymentVouchersController(
            Serilog.ILogger logger,
            ISupplierService supplierService,
            IChartOfAccountService chartOfAccountService,
            ISupplierPaymentVoucherService supplierPaymentVoucherService,
            IVwSupplierPaymentDetailService vwSupplierPaymentDetailService)
            : base(logger)
        {
            _supplierService = supplierService;
            _chartOfAccountService = chartOfAccountService;
            _supplierPaymentVoucherService = supplierPaymentVoucherService;
            _vwSupplierPaymentDetailService = vwSupplierPaymentDetailService;
        }

        public async Task<IActionResult> Details()
        {
            SupplierPaymentVoucherForm dto = new SupplierPaymentVoucherForm();
            dto.Suppliers = await _supplierService.GetAllAsync();
            dto.Accounts = await _chartOfAccountService.GetAllAsync();
            dto.SupplierPaymentVoucher.ReferenceCode = await _supplierPaymentVoucherService.GenerateNextReferenceCodeAsync();
            return View(dto);
        }

        public async Task<IActionResult> Preview(Guid id)
        {
            var dtos = await _vwSupplierPaymentDetailService.GetByVoucherIdAsync(id);
            return View(dtos);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SupplierPaymentVoucherForm dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;

                dto.Suppliers = await _supplierService.GetAllAsync();
                dto.Accounts = await _chartOfAccountService.GetAllAsync();

                return View(nameof(Details), dto);
            }

            try
            {
                var result = await _supplierPaymentVoucherService.CreateAsync(dto.SupplierPaymentVoucher);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = NotifiAndAlertsResources.SavedSuccessfully;
                    return Redirect($"~/Dashboard/SupplierPaymentVouchers/Index");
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

            dto.Suppliers = await _supplierService.GetAllAsync();
            dto.Accounts = await _chartOfAccountService.GetAllAsync();

            return View(nameof(Details), dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PaySingleInvoice([Bind(Prefix = "SupplierPaymentVoucher")] SupplierPaymentVoucherDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = ValidationResources.ValidationError;
                var form = new SupplierPaymentVoucherForm
                {
                    SupplierPaymentVoucher = dto,
                    Suppliers = await _supplierService.GetAllAsync(),
                    Accounts = await _chartOfAccountService.GetAllAsync()
                };
                return View(nameof(Details), form);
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

            var retryForm = new SupplierPaymentVoucherForm
            {
                SupplierPaymentVoucher = dto,
                Suppliers = await _supplierService.GetAllAsync(),
                Accounts = await _chartOfAccountService.GetAllAsync()
            };
            return Redirect($"~/Dashboard/PurchaseInvoices/View?id={dto.PurchaseInvoiceIds.FirstOrDefault()}");
        }
    }
}
