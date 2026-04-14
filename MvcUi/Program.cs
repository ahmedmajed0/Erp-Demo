using BL.Contracts.GeneralService;
using BL.Contracts.GeneralService.CMS;
using BL.Contracts.GeneralService.DateTimeSettings;
using BL.Contracts.GeneralService.Notification;
using BL.Contracts.GeneralService.Permission;
using BL.Contracts.GeneralService.RoleManagement;
using BL.Contracts.GeneralService.UserManagement;
using BL.Contracts.IMapper;
using BL.Contracts.Services.Accounting.JournalEntry;
using BL.Contracts.Services.Accounting.OpeningBalance;
using BL.Contracts.Services.Attachment;
using BL.Contracts.Services.Category;
using BL.Contracts.Services.Inventory;
using BL.Contracts.Services.PaymentTerm;
using BL.Contracts.Services.Product;
using BL.Contracts.Services.Purchase.PurchaseInvoice;
using BL.Contracts.Services.Purchase.Supplier;
using BL.Contracts.Services.Purchase.SupplierPayment;
using BL.Contracts.Services.ReferenceCodeSequence;
using BL.Contracts.Services.Tax;
using BL.Contracts.Services.Unit;
using BL.Contracts.Services.Warehouse;
using BL.GeneralService.CMS;
using BL.GeneralService.DateTimeSettings;
using BL.GeneralService.Permission;
using BL.GeneralService.Permission.Filters;
using BL.GeneralService.RoleManagement;
using BL.GeneralService.UserManagement;
using BL.Mapper;
using BL.Mapper.Base;
using BL.Services.Accounting.JournalEntry;
using BL.Services.Accounting.OpeningBalance;
using BL.Services.Attachment;
using BL.Services.Category;
using BL.Services.GeneralService;
using BL.Services.GeneralService.CMS;
using BL.Services.GeneralService.Notification;
using BL.Services.Inventory;
using BL.Services.PaymentTerm;
using BL.Services.Product;
using BL.Services.Purchase.PurchaseInvoice;
using BL.Services.Purchase.Supplier;
using BL.Services.Purchase.SupplierPayment;
using BL.Services.ReferenceCodeSequence;
using BL.Services.Tax;
using BL.Services.Unit;
using BL.Services.Warehouse;
using DAL.ApplicationContext;
using DAL.Contracts.Repositories;
using DAL.Contracts.Sass.Context;
using DAL.Contracts.UnitOfWork;
using DAL.Repositories;
using DAL.Sass.Context;
using DAL.UnitOfWork;
using Domains.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using Resources;
using Resources.Enumerations;
using Serilog;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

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
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));
//builder.Services.AddAutoMapper(typeof(Program)); // Assuming 'Program' contains AutoMapper profiles
//builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);


// Register Serilog logger
builder.Services.AddSingleton<Serilog.ILogger>(Log.Logger);

//  Register TimeZoneService as Singleton (???? ??? Cache)
builder.Services.AddScoped<ITimeZoneService, TimeZoneService>();

// Register repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped(typeof(IBaseMapper), typeof(BaseMapper));



//Product
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IVwProductService, VwProductService>();

//CMS
builder.Services.AddScoped<ISmsService, SmsService>();
builder.Services.AddScoped<ICacheService, CacheService>();
builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();

//DateTime Settings
builder.Services.AddScoped<IDateTimeService, DateTimeService>();

//Sass Service 
builder.Services.AddScoped<IRequestContextService, RequestContextService>();

//Supplier
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ISupplierBalanceService, SupplierBalanceService>();
builder.Services.AddScoped<ISupplierBalanceQueryService, SupplierBalanceQueryService>();



//SupplierPayments
builder.Services.AddScoped<ISupplierPaymentService, SupplierPaymentService>();
builder.Services.AddScoped<ISupplierPaymentDocumentService, SupplierPaymentDocumentService>();

// Journal 
builder.Services.AddScoped<IJournalEntryService, JournalEntryService>();
builder.Services.AddScoped<IPurchaseJournalService, PurchaseJournalService>();


//PurchaseInvoice
builder.Services.AddScoped<IPurchaseInvoiceService, PurchaseInvoiceService>();
builder.Services.AddScoped<IPurchaseInvoiceDocumentService, PurchaseInvoiceDocumentService>();
builder.Services.AddScoped<IPurchaseInvoiceFinancialService, PurchaseInvoiceFinancialService>();

//ReferenceCodeCounter
builder.Services.AddScoped<IReferenceCodeSequenceService, ReferenceCodeSequenceService>();

//Payment Term
builder.Services.AddScoped<IPaymentTermService, PaymentTermService>();

//Attachment
builder.Services.AddScoped<IAttachmentService, AttachmentService>();




//Tax
builder.Services.AddScoped<ITaxService, TaxService>();

//Accounting
builder.Services.AddScoped<IOpeningBalanceService, OpeningBalanceService>();


//Inventories
builder.Services.AddScoped<IInventoryService, InventoryService>();



//Warehouse
builder.Services.AddScoped<IWarehouseService, WarehouseService>();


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
