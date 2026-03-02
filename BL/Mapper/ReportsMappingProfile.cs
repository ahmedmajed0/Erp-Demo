using Domains.Entities.Organization;
using Domains.Procedures.Reports.Financial.BalanceSheet;
using Domains.Procedures.Reports.Financial.ProfitAndLoss;
using Domains.Procedures.Reports.Financial.TrialBalance;
using Domains.Procedures.Reports.Operational.Customer;
using Domains.Procedures.Reports.Operational.Purchase;
using Domains.Procedures.Reports.Operational.Sales;
using Domains.Procedures.Reports.Operational.Stock;
using Domains.Procedures.Reports.Operational.Supplier;
using Domains.Views.Organization;
using Domains.Views.Reports.Operational.Stock;
using Shared.DTOs.Organization;
using Shared.DTOs.Reports.Financial.BalanceSheet;
using Shared.DTOs.Reports.Financial.ProfitAndLoss;
using Shared.DTOs.Reports.Financial.TrialBalance;
using Shared.DTOs.Reports.Operational.Customer;
using Shared.DTOs.Reports.Operational.Purchase;
using Shared.DTOs.Reports.Operational.Sales;
using Shared.DTOs.Reports.Operational.Stock;
using Shared.DTOs.Reports.Operational.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{
    public partial class MappingProfile
    {
        private void ConfigureReportsMappings()
        {
            #region Operational Reports
            CreateMap<SpStockReport, SpStockReportDto>().ReverseMap();
            CreateMap<VwStockReportKPI, VwStockReportKPIDto>().ReverseMap();

            //Sales
            CreateMap<SpSalesDashboardKpi, SpSalesDashboardKpiDto>().ReverseMap();
            CreateMap<SpSalesTrendChart, SpSalesTrendChartDto>().ReverseMap();
            CreateMap<SpTopBuyingCustomer, SpTopBuyingCustomerDto>().ReverseMap();
            CreateMap<SpTopSellingProduct, SpTopSellingProductDto>().ReverseMap();

            //Purchase
            CreateMap<SpPurchaseDashboardKpi, SpPurchaseDashboardKpiDto>().ReverseMap();
            CreateMap<SpPurchaseTrendChart, SpPurchaseTrendChartDto>().ReverseMap();
            CreateMap<SpTopReturnedProductsBySupplier, SpTopReturnedProductsBySupplierDto>().ReverseMap();


            //Customer
            CreateMap<SpCustomerBalanceReport, SpCustomerBalanceReportDto>().ReverseMap();
            CreateMap<SpCustomerBalanceReportKpi, SpCustomerBalanceReportKpiDto>().ReverseMap();

            //Supplier
            CreateMap<SpSupplierBalanceReport, SpSupplierBalanceReportDto>().ReverseMap();
            CreateMap<SpSupplierBalanceReportKpi, SpSupplierBalanceReportKpiDto>().ReverseMap();

            #endregion


            #region Finanicial Reports

            //ProfitAndLoss
            CreateMap<SpProfitAndLossStatement, SpProfitAndLossStatementDto>().ReverseMap();
            CreateMap<SpTrialBalance, SpTrialBalanceDto>().ReverseMap();
            CreateMap<SpBalanceSheet, SpBalanceSheetDto>().ReverseMap();

            #endregion

        }
    }
}
