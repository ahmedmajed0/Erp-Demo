using BL.Contracts.GeneralService;
using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.GeneralService.Notification;
using BL.Contracts.GeneralService.Permission;
using BL.Contracts.GeneralService.RoleManagement;
using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.ChartOfAccount;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Category;
using BL.Contracts.Services.Client;
using BL.Contracts.Services.Customer;
using BL.Contracts.Services.CustomerPaymentVoucher;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.Inventory.InventoryCount;
using BL.Contracts.Services.Organization;
using BL.Contracts.Services.Package;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.PurchaseOrder;
using BL.Contracts.Services.Purchase.PurchaseReturn;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Reports.Financial.BalanceSheet;
using BL.Contracts.Services.Reports.Financial.ProfitAndLoss;
using BL.Contracts.Services.Reports.Financial.TrialBalance;
using BL.Contracts.Services.Reports.Operational.Customer;
using BL.Contracts.Services.Reports.Operational.Purchase;
using BL.Contracts.Services.Reports.Operational.Sales;
using BL.Contracts.Services.Reports.Operational.Stock;
using BL.Contracts.Services.Reports.Operational.Supplier;
using BL.Contracts.Services.Sales.SalesInvoice;
using BL.Contracts.Services.Sales.SalesQuote;
using BL.Contracts.Services.Sales.SalesReturn;
using BL.Contracts.Services.Settings;
using BL.Contracts.Services.Subscription;
using BL.Contracts.Services.Supplier;
using BL.Contracts.Services.SupplierPaymentVoucher;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Unit;
using BL.Contracts.Services.Warehouse;
using BL.Contracts.Services.Warehouse.WarehouseTransfer;
using BL.GeneralService.CMS;
using BL.GeneralService.DateTimeSettings;
using BL.GeneralService.Permission;
using BL.GeneralService.Permission.Filters;
using BL.GeneralService.RoleManagement;
using BL.GeneralService.UserManagement;
using BL.Mapper;
using BL.Mapper.Base;
using BL.Services.Accounting.ChartOfAccount;
using BL.Services.Accounting.JournalEntry;
using BL.Services.Accounting.OpeningBalance;
using BL.Services.Attachment;
using BL.Services.Category;
using BL.Services.Client;
using BL.Services.Customer;
using BL.Services.CustomerPaymentVoucher;
using BL.Services.GeneralService;
using BL.Services.GeneralService.CMS;
using BL.Services.GeneralService.Notification;
using BL.Services.Inventory;
using BL.Services.Inventory.InventoryCount;
using BL.Services.Organization;
using BL.Services.Package;
using BL.Services.PaymentTerm;
using BL.Services.Product;
using BL.Services.Purchase.PurchaseInvoice;
using BL.Services.Purchase.PurchaseOrder;
using BL.Services.Purchase.PurchaseReturn;
using BL.Services.ReferenceCodeSequence;
using BL.Services.Reports.Financial.BalanceSheet;
using BL.Services.Reports.Financial.ProfitAndLoss;
using BL.Services.Reports.Financial.TrialBalance;
using BL.Services.Reports.Operational.Customer;
using BL.Services.Reports.Operational.Purchase;
using BL.Services.Reports.Operational.Sales;
using BL.Services.Reports.Operational.Stock;
using BL.Services.Reports.Operational.Supplier;
using BL.Services.Sales.SalesInvoice;
using BL.Services.Sales.SalesQuote;
using BL.Services.Sales.SalesReturn;
using BL.Services.Settings;
using BL.Services.Subscription;
using BL.Services.Supplier;
using BL.Services.SupplierPaymentVoucher;
using BL.Services.Tax;
using BL.Services.Unit;
using BL.Services.Warehouse;
using BL.Services.Warehouse.WarehouseTransfer;
using DAL.ApplicationContext;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.Sass.CurrentOrganization;
using DAL.Contracts.Sass.CurrentUser;
using DAL.Contracts.UnitOfWork;
using DAL.Repositories;
using DAL.Sass.Context;
using DAL.Sass.CurrentOrganization;
using DAL.Sass.CurrentUser;
using DAL.UnitOfWork;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Domains.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Resources;
using Resources.Enumerations;
using Serilog;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    // Password settings
    options.Password.RequiredLength = 6;             // Minimum length of 6 characters
    options.Password.RequireDigit = false;            // At least one numeric digit
    options.Password.RequireLowercase = false;        // At least one lowercase character
    options.Password.RequireUppercase = false;        // At least one uppercase character
    options.Password.RequireNonAlphanumeric = false;  // At least one special character
                                                      // User settings
    options.User.RequireUniqueEmail = true;          // Email must be unique

})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();


// Configure Application Cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";           // Changed from /Account/Login
    options.LogoutPath = "/Auth/Logout";         // Changed from /Account/Logout
    options.AccessDeniedPath = "/Auth/AccessDenied"; // Changed from /Account/AccessDenied
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;

    // CRITICAL: Prevent redirect loops
    options.Events = new CookieAuthenticationEvents
    {
        OnRedirectToLogin = context =>
        {
            // If we're already on the login page, don't redirect again
            if (context.Request.Path.StartsWithSegments("/Auth/Login"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            // Normal redirect to login
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        }
    };
});

// Localization configuration
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");



// Configure Serilog for logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();


builder.Services.AddSession(options =>
{
    options.Cookie.Name = "SecureOrgSession";
    options.Cookie.SameSite = SameSiteMode.Strict;
    // Conditional based on environment
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
});

// Auto Mapper
builder.Services.AddAutoMapper(typeof(Program)); // Assuming 'Program' contains AutoMapper profiles
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);


// Register Serilog logger
builder.Services.AddSingleton<Serilog.ILogger>(Log.Logger);

//  Register TimeZoneService as Singleton (???? ??? Cache)
builder.Services.AddScoped<ITimeZoneService, TimeZoneService>();

// Register repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(IBaseMapper), typeof(BaseMapper));

// Plan Service
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IPlanFieldsService, PlanFieldsService>();

//Subscription
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();

//Client
builder.Services.AddScoped<IClientService, ClientService>();

//Product
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IVwProductService, VwProductService>();
builder.Services.AddScoped<ISpGetProductService, SpGetProductService>();

//CMS
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

//DateTime Settings
builder.Services.AddScoped<IDateTimeService, DateTimeService>();

// Settings
builder.Services.AddScoped<ISettingService, SettingService>();

//Sass Service 
builder.Services.AddScoped<IRequestContextService, RequestContextService>();
builder.Services.AddScoped<ICurrentOrganizationService, CurrentOrganizationService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


//Supplier
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ISupplierBalanceService, SupplierBalanceService>();
builder.Services.AddScoped<ISupplierStatementService, SupplierStatementService>();
builder.Services.AddScoped<IVwSupplierWithBalanceService, VwSupplierWithBalanceService>();
builder.Services.AddScoped<ISpSupplierFinancialSummaryService, SpSupplierFinancialSummaryService>();

//Customer
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerBalanceService, CustomerBalanceService>();
builder.Services.AddScoped<ICustomerStatementService, CustomerStatementService>();
builder.Services.AddScoped<IVwCustomersWithBalanceService, VwCustomersWithBalanceService>();
builder.Services.AddScoped<ISpGetCustomerFinancialSummaryService, SpGetCustomerFinancialSummaryService>();



//SupplierPaymentVoucher
builder.Services.AddScoped<ISupplierPaymentVoucherService, SupplierPaymentVoucherService>();
builder.Services.AddScoped<IVwSupplierPaymentDetailService, VwSupplierPaymentDetailService>();
builder.Services.AddScoped<IVwSupplierPaymentService, VwSupplierPaymentService>();

// Journal 
builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
builder.Services.AddScoped<IVwJournalEntryService, VwJournalEntryService>();
builder.Services.AddScoped<ISalesJournalService, SalesJournalService>();
builder.Services.AddScoped<IPurchaseJournalService, PurchaseJournalService>();


//PurchaseInvoice
builder.Services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
builder.Services.AddScoped<IVwPurchaseInvoiceService, VwPurchaseInvoiceService>();
builder.Services.AddScoped<IPurchaseInvoiceItemService, PurchaseInvoiceItemService>();
builder.Services.AddScoped<IVwPurchaseInvoiceDetailService, VwPurchaseInvoiceDetailService>();
builder.Services.AddScoped<IPurchaseInvoiceFinancialService, PurchaseInvoiceFinancialService>();
builder.Services.AddScoped<IPurchaseInvoiceQueryService, PurchaseInvoiceQueryService>();

//Purchase Order
builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
builder.Services.AddScoped<IVwPurchaseOrderService, VwPurchaseOrderService>();
builder.Services.AddScoped<IVwPurchaseOrderDetailService, VwPurchaseOrderDetailService>();
builder.Services.AddScoped<IPurchaseOrderItemService, PurchaseOrderItemService>();
builder.Services.AddScoped<IPurchaseOrderQueryService, PurchaseOrderQueryService>();

//Purchase Returns
builder.Services.AddScoped<IPurchaseReturnService, PurchaseReturnService>();
builder.Services.AddScoped<IVwPurchaseReturnService, VwPurchaseReturnService>();
builder.Services.AddScoped<IPurchaseReturnUsageService, PurchaseReturnUsageService>();
builder.Services.AddScoped<IVwPurchaseReturnDetailService, VwPurchaseReturnDetailService>();
builder.Services.AddScoped<IPurchaseReturnItemService, PurchaseReturnItemService>();
builder.Services.AddScoped<IPurchaseReturnQueryService, PurchaseReturnQueryService>();

//Sqles Quotes
builder.Services.AddScoped<ISalesQuoteService, SalesQuoteService>();
builder.Services.AddScoped<IVwSalesQuoteDetailService, VwSalesQuoteDetailService>();
builder.Services.AddScoped<ISalesQuoteQueryService, SalesQuoteQueryService>();
builder.Services.AddScoped<ISalesQuoteItemService, SalesQuoteItemService>();


//Sales Invoice
builder.Services.AddScoped<ISalesInvoiceService, SalesInvoiceService>();
builder.Services.AddScoped<ISalesInvoiceItemService, SalesInvoiceItemService>();
builder.Services.AddScoped<IVwSalesInvoiceDetailService, VwSalesInvoiceDetailService>();
builder.Services.AddScoped<ISalesInvoiceQueryService, SalesInvoiceQueryService>();
builder.Services.AddScoped<ISalesInvoiceFinancialService, SalesInvoiceFinancialService>();

// Sales Return
builder.Services.AddScoped<ISalesReturnService, SalesReturnService>();
builder.Services.AddScoped<ISalesReturnItemService, SalesReturnItemService>();
builder.Services.AddScoped<ISalesReturnUsageService, SalesReturnUsageService>();
builder.Services.AddScoped<IVwSalesReturnDetailService, VwSalesReturnDetailService>();
builder.Services.AddScoped<ISalesReturnQueryService, SalesReturnQueryService>();
builder.Services.AddScoped<IVwSalesReturnService, VwSalesReturnService>();



//Customer Payment Voucher
builder.Services.AddScoped<IVwCustomerPaymentDetailService, VwCustomerPaymentDetailService>();
builder.Services.AddScoped<ICustomerPaymentVoucherService, CustomerPaymentVoucherService>();
builder.Services.AddScoped<IVwCustomerPaymentService, VwCustomerPaymentService>();


//ReferenceCodeCounter
builder.Services.AddScoped<IReferenceCodeSequenceService, ReferenceCodeSequenceService>();

//Payment Term
builder.Services.AddScoped<IPaymentTermService, PaymentTermService>();

//Attachment
builder.Services.AddScoped<IAttachmentService, AttachmentService>();




//Tax
builder.Services.AddScoped<ITaxService, TaxService>();

//Accounting
builder.Services.AddScoped<IChartOfAccountService, ChartOfAccountService>();
builder.Services.AddScoped<IOpeningBalanceService, OpeningBalanceService>();
builder.Services.AddScoped<IVwChartOfAccountService, VwChartOfAccountService>();
builder.Services.AddScoped<IOrganizationAccountingSettingService, OrganizationAccountingSettingService>();


//Inventories
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IInventoryCountService, InventoryCountService>();
builder.Services.AddScoped<IVwInventoryCountService, VwInventoryCountService>();
builder.Services.AddScoped<IVwInventoryProductService, VwInventoryProductService>();
builder.Services.AddScoped<IInventoryCountDetailService, InventoryCountDetailService>();
builder.Services.AddScoped<IInventoryTransactionService, InventoryTransactionService>();
builder.Services.AddScoped<IVwInventoryCountDetailService, VwInventoryCountDetailService>();
builder.Services.AddScoped<IVwInventoryTransactionService, VwInventoryTransactionService>();
builder.Services.AddScoped<ISpGetInventoryTransactionService, SpGetInventoryTransactionService>();



//Warehouse
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IVwWarehouseInventoryService, VwWarehouseInventoryService>();


//Warehouse Transfer
builder.Services.AddScoped<IWarehouseTransferService, WarehouseTransferService>();
builder.Services.AddScoped<IVwWarehouseTransferService, VwWarehouseTransferService>();




//Organization
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IOrganizationSizeService, OrganizationSizeService>();
builder.Services.AddScoped<IOrganizationSectorService, OrganizationSectorService>();
builder.Services.AddScoped<IVwOrganizationRoleService, VwOrganizationRoleService>();
builder.Services.AddScoped<IVwOrganizationUserService, VwOrganizationUserService>();
builder.Services.AddScoped<IOrganizationUserService, OrganizationUserService>();


//User
builder.Services.AddScoped<IAuthRedirectService, AuthRedirectService>();
builder.Services.AddScoped<ITenantRegistrationService, TenantRegistrationService>();
builder.Services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();




//Permission
builder.Services.AddScoped<IPermissionCacheService, PermissionCacheService>();
builder.Services.AddScoped<IRoleManagementService, RoleManagementService>();
builder.Services.AddScoped<IOrganizationPermissionService, OrganizationPermissionService>();

builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();


//Operational Reports
builder.Services.AddScoped<IStockReportService, StockReportService>();
builder.Services.AddScoped<ISalesReportService, SalesReportService>();
builder.Services.AddScoped<IPurchaseReportService, PurchaseReportService>();
builder.Services.AddScoped<ICustomerReportService, CustomerReportService>();
builder.Services.AddScoped<ISupplierReportService, SupplierReportService>();



//Financial Reports
builder.Services.AddScoped<IProfitAndLossStatementReportService, ProfitAndLossStatementReportService>();
builder.Services.AddScoped<IBalanceSheetService, BalanceSheetService>();
builder.Services.AddScoped<ITrialBalanceService, TrialBalanceService>();



var app = builder.Build();


// Use resources for multi-language support
ResourceManager.CurrentLanguage = Language.Arabic;
// Use resources for multi-language support
var supportedCultures = new List<CultureInfo>
{
    new CultureInfo("en-US"),
    new CultureInfo("ar-EG")
};

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ResourceManager.GetCultureName(ResourceManager.CurrentLanguage)),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider(), // Check culture from cookies
        new AcceptLanguageHeaderRequestCultureProvider() // Fallback to header if no cookie
    }
});

app.Use(async (context, next) =>
{
    var feature = context.Features.Get<IRequestCultureFeature>();
    var culture = feature?.RequestCulture.Culture.Name ?? "ar-EG"; // Fallback to default if null

    // Proceed to the next middleware in the pipeline
    await next();
});





// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession(); // Add this line

app.MapStaticAssets();

app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();



// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
    var dbContext = services.GetRequiredService<ApplicationDbContext>();

    // Apply migrations
    await dbContext.Database.MigrateAsync();

    // Seed data
    await ContextConfigurations.SeedDataAsync(dbContext, userManager, roleManager);
}


app.Run();
