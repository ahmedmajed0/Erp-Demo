using Microsoft.EntityFrameworkCore.Migrations;
using Shared.DTOs.Accounting.ChartOfAccount;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AllViews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //VwChartOfAccounts
            migrationBuilder.Sql(@"
            CREATE OR ALTER VIEW [dbo].[VwChartOfAccounts]
            AS
            SELECT c.Id,
            c.OrganizationId,
            c.Code,
            c.ParentId,
            c.NameAr,
            c.NameEn,
            c.AccountNature,
            c.IsDeleted,
            c.AccountCategory,
            c.AccountStatus,
            p.Code AS ParentCode,
            p.NameAr AS ParentNameAr,
            p.NameEn AS ParentNameEn, 
                              c.CreatedDateUtc, c.Description
            FROM     dbo.TbChartOfAccounts AS c LEFT OUTER JOIN
                              dbo.TbChartOfAccounts AS p ON c.ParentId = p.Id
				              where c.IsDeleted = 0
            ");

            //VwCustomerPaymentDetails
            migrationBuilder.Sql(@"
            CREATE OR ALTER VIEW [dbo].[VwCustomerPaymentDetails]
            AS
            SELECT 
                cpv.Id AS VoucherId,
                cpv.OrganizationId,
                cpv.AccountId,
                cpv.ReferenceCode,
                cpv.TotalAmount, 
                cpv.PaymentDate,
                cpv.Type,
                cpv.IsDeleted,
                cpv.Description,
                cpv.PayOldFirst, 

                cpvi.Id AS VoucherItemId,
                cpvi.SalesInvoiceId,
				si.ReferenceCode as InvoiceReferenceCode,
                cpvi.PaidAmount,

                ac.Code AS AccountCode,
                ac.NameAr AS AccountNameAr, 
                ac.NameEn AS AccountNameEn
            FROM dbo.TbCustomerPaymentVouchers cpv
            INNER JOIN dbo.TbCustomerPaymentVoucherItems cpvi 
                ON cpv.Id = cpvi.VoucherId
			INNER JOIN dbo.TbSalesInvoices si
				ON si.Id = cpvi.SalesInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON cpv.AccountId = ac.Id;");

            //VwCustomerPayments
            migrationBuilder.Sql(@"                
                CREATE OR ALTER VIEW [dbo].[VwCustomerPayments] 
                AS
                SELECT
                cpv.Id AS VoucherId,
                cpv.OrganizationId,
                cpv.CustomerId,
                cpv.AccountId, 
                cpv.ReferenceCode,
                cpv.TotalAmount,
                cpv.PaymentDate,
                cpv.Type,
                cpv.IsDeleted, 
                cpv.CreatedDateUtc,
                cpv.Description,
                cpv.PayOldFirst,
                cust.Name as CustomerName, 
                cust.Phone as CustomerPhone,
                cust.Email as CustomerEmail, 
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbCustomerPaymentVouchers  cpv INNER JOIN
                                  dbo.TbCustomers cust ON cpv.CustomerId = cust.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON cpv.AccountId = acc.Id");


            //VwCustomersWithBalances
            migrationBuilder.Sql(@"
            CREATE OR ALTER view [dbo].[VwCustomersWithBalances] 
            as 
            SELECT 
            c.Id,
            c.OrganizationId,
            c.Name,
            c.ReferenceCode,
            c.Phone,
            c.Email,
            c.IsBusinessCustomer, 
            c.BusinessName,
            c.VATNumber,
            c.WebsiteUrl,
            c.IsDeleted,
            c.CreatedDateUtc,
            cb.Id AS CustomerBalanceId,
            cb.Balance
            FROM     dbo.TbCustomers c INNER JOIN dbo.TbCustomerBalances cb
		             ON c.Id = cb.CustomerId
		             where c.IsDeleted = 0");


            //VwInventoryCountDetails
            migrationBuilder.Sql(@"
            CREATE OR ALTER view [dbo].[VwInventoryCountDetails]
            as 
            SELECT 
            icd.Id,
            icd.ProductId,
            icd.InventoryCountId,
            icd.SystemQty,
            icd.ActualQty, 
            icd.UnitCost,
            icd.TotalValue,
            icd.Notes,
            icd.IsDeleted,
            p.Title as ProductTitle,
            p.BarCode as ProductBarCode,
            u.Id AS UnitId, 
            u.TitleAr as UnitTitleAr,
            u.TitleEn as UnitTitleEn
            FROM     dbo.TbInventoryCountDetails icd INNER JOIN
                              dbo.TbProducts p ON icd.ProductId = p.Id INNER JOIN
                              dbo.TbUnits u ON p.UnitId = u.Id");


            //VwInventoryCounts
            migrationBuilder.Sql(@"
            CREATE OR ALTER view [dbo].[VwInventoryCounts]
            as
            SELECT 
            ic.Id as InventoryCountId,
            ic.WarehouseId,
            ic.GainAccountId,
            ic.LossAccountId,
            ic.CountDateUtc,
            ic.Status, 
			ic.ReferenceCode,
            ic.Notes,
            ic.ApprovedBy,
            ic.ApprovedDateUTC,
            ic.IsDeleted,
            w.NameAr as WarehouseNameAr,
            w.NameEn as WarehouseNameEn,
            w.OrganizationId,
            gainAcc.Code as GainAccountCode,
            gainAcc.NameAr AS GainAccountNameAr, 
            gainAcc.NameEn AS GainAccountNameEn,
            lossAcc.Code as LossAccountCode,
            lossAcc.NameAr AS LossAccountNameAr, 
            lossAcc.NameEn AS LossAccountNameEn,
			(u.FirstName + ' ' + u.LastName) AS ApprovedByName,
			u.Email AS ApprovedByEmail,
			u.PhoneNumber AS ApprovedByPhoneNumber
            FROM     dbo.TbInventoryCounts ic INNER JOIN dbo.TbWarehouses w
            ON ic.WarehouseId = w.Id INNER JOIN dbo.TbChartOfAccounts gainAcc
            ON ic.GainAccountId = gainAcc.Id  INNER JOIN dbo.TbChartOfAccounts lossAcc
            on ic.LossAccountId = lossAcc.Id  left JOIN AspNetUsers u
			on u.Id = ic.ApprovedBy");


            //VwInventoryProducts
            migrationBuilder.Sql(@"
            CREATE OR ALTER view [dbo].[VwInventoryProducts]
            as
            SELECT
            dbo.TbInventories.Id as InventoryId,
            dbo.TbInventories.WarehouseId,
            dbo.TbInventories.AvailableQuantity,
            dbo.TbInventories.OpeningBalance,
            dbo.TbInventories.OrganizationId,
            dbo.TbInventories.IsDeleted,
            dbo.TbProducts.Id AS ProductId, 
            dbo.TbProducts.Title as ProductTitle,
            dbo.TbProducts.BarCode,
            dbo.TbProducts.SalesPrice,
            dbo.TbProducts.PurchasePrice,
            dbo.TbProducts.ReorderPoint,
            dbo.TbUnits.Id as UnitId,
            dbo.TbUnits.TitleAr as UnitTitleAr,
            dbo.TbUnits.TitleEn as UnitTitleEn
            FROM     dbo.TbInventories INNER JOIN
                              dbo.TbProducts ON dbo.TbInventories.ProductId = dbo.TbProducts.Id INNER JOIN
                              dbo.TbUnits ON dbo.TbProducts.UnitId = dbo.TbUnits.Id");


            //VwInventoryTransactions
            migrationBuilder.Sql(@"
            CREATE OR ALTER view [dbo].[VwInventoryTransactions] 
            as
            SELECT
            dbo.TbWarehouses.Id AS WarehouseId,
            dbo.TbWarehouses.NameAr AS WarehouseNameAr,
            dbo.TbWarehouses.NameEn AS WarehouseNameEn,
            dbo.TbInventoryTransactions.Id AS InventoryTransactionId, 
            dbo.TbInventoryTransactions.Type,
            dbo.TbInventoryTransactions.Quantity,
            dbo.TbInventoryTransactions.CostPerUnit,
            dbo.TbInventoryTransactions.IsDeleted,
            dbo.TbProducts.Id AS ProductId,
            dbo.TbProducts.BarCode, 
            dbo.TbProducts.PurchasePrice,
            dbo.TbInventoryTransactions.CreatedDateUtc,
            dbo.AspNetUsers.Email AS CreatedByEmail,
            dbo.TbWarehouses.OrganizationId,
            dbo.TbInventoryTransactions.CreatedBy AS CreatedById, 
            dbo.TbProducts.UnitId,
            dbo.TbProducts.CategoryId,
            dbo.TbProducts.Title
            FROM     dbo.TbWarehouses INNER JOIN
                  dbo.TbInventoryTransactions ON dbo.TbWarehouses.Id = dbo.TbInventoryTransactions.WarehouseId INNER JOIN
                  dbo.TbProducts ON dbo.TbInventoryTransactions.ProductId = dbo.TbProducts.Id INNER JOIN
                  dbo.AspNetUsers ON dbo.AspNetUsers.Id = dbo.TbInventoryTransactions.CreatedBy");


            //VwJournalEntries
            migrationBuilder.Sql(@"
            CREATE OR ALTER   VIEW [dbo].[VwJournalEntries]
            AS
            SELECT 
                je.Id,
                je.OrganizationId,
                je.EntryDate,
                je.ReferenceCode,
                je.Description,
                je.IsPosted,
                je.IsDeleted,

    

                COUNT(CASE WHEN jel.IsDeleted = 0 THEN 1 END) AS LinesCount,
    
                SUM(CASE WHEN jel.IsDeleted = 0 THEN jel.Debit ELSE 0 END) AS TotalDebit,
    
                SUM(CASE WHEN jel.IsDeleted = 0 THEN jel.Credit ELSE 0 END) AS TotalCredit
    
    
            FROM TbJournalEntries je
            LEFT JOIN TbJournalEntryLines jel ON je.Id = jel.JournalEntryId
            WHERE je.IsDeleted = 0  
            GROUP BY 
                je.Id,
                je.OrganizationId,
                je.EntryDate,
                je.ReferenceCode,
                je.Description,
                je.IsPosted,
                je.IsDeleted");


            //VwProducts
            migrationBuilder.Sql(@"
            CREATE OR ALTER   view [dbo].[VwProducts]
            as
            SELECT
            p.Id AS ProductId,
            p.Title AS ProductName
            , p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.ProductType,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr AS UnitTitleAr,
            u.TitleEn AS UnitTitleEn,
            p.CategoryId, 
            c.TitleAr AS CategoryTitleAr,
            c.TitleEn AS CategoryTitleEn,
            p.OrganizationId,
            org.Name AS OrganizationName,
            COALESCE (SUM(inv.AvailableQuantity), 0) AS TotalAvailableQuantity, COALESCE (SUM(inv.OpeningBalance), 0) 
                              AS TotalOpeningBalance, COUNT(inv.Id) AS NumberOfInventories
            FROM     dbo.TbProducts AS p LEFT OUTER JOIN
                              dbo.TbInventories AS inv ON p.Id = inv.ProductId LEFT OUTER JOIN
                              dbo.TbUnits AS u ON p.UnitId = u.Id LEFT OUTER JOIN
                              dbo.TbCategories AS c ON p.CategoryId = c.Id LEFT OUTER JOIN
                              dbo.TbOrganizations AS org ON p.OrganizationId = org.Id
            GROUP BY 
            p.Id,
            p.Title,
            p.BarCode,
            p.Description,
            p.SalesPrice,
            p.PurchasePrice,
            p.ReorderPoint,
            p.ProductType,
            p.IsDeleted,
            p.CreatedDateUtc,
            p.UnitId,
            u.TitleAr,
            u.TitleEn,
            p.CategoryId,
            c.TitleAr,
            c.TitleEn,
            p.OrganizationId,
            org.Name");


            //VwPurchaseInvoiceDetails
            migrationBuilder.Sql(@"CREATE OR ALTER View [dbo].[VwPurchaseInvoiceDetails] as
            SELECT 
			pi.Id,
            pi.OrganizationId,
			pi.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pi.SupplierId,
            pi.IssueDate, 
            pi.DueDate,
			pi.SupplyDate,
            pi.ReferenceCode,
            pi.Description,
            pi.Notes,
            pi.SubTotal,
            pi.TotalTax, 
            pi.NetTotal,
            pi.IsDeleted,
            pi.CreatedDateUtc,
            pi.Status,
            pi.TotalDiscount,
            pi.RemainingAmountToPay,
            pi.PaymentStatus,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pi.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON pi.OrganizationId = org.Id
		             where pi.IsDeleted = 0 ");


            //VwPurchaseInvoices
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwPurchaseInvoices] as
            SELECT 
			pi.Id,
            pi.OrganizationId,
			pi.WarehouseId,
            pi.SupplierId,
            pi.IssueDate, 
            pi.DueDate,
			pi.SupplyDate,
            pi.ReferenceCode,
            pi.Description,
            pi.Notes,
            pi.SubTotal,
            pi.TotalTax, 
            pi.NetTotal,
            pi.IsDeleted,
            pi.CreatedDateUtc,
            pi.Status,
            pi.TotalDiscount,
            pi.RemainingAmountToPay,
            pi.PaymentStatus,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode
            FROM     dbo.TbPurchaseInvoices pi INNER JOIN
                     dbo.TbSuppliers sup ON pi.SupplierId = sup.Id
		             where pi.IsDeleted = 0 ");


            //VwPurchaseOrderDetails
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwPurchaseOrderDetails] as
            SELECT 
			po.Id,
            po.OrganizationId,
			po.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            po.SupplierId,
            po.IssueDate, 
            po.DueDate,
            po.ReferenceCode,
            po.Description,
            po.Notes,
            po.SubTotal,
            po.TotalTax, 
            po.NetTotal,
            po.IsDeleted,
            po.CreatedDateUtc,
            po.Status,
            po.TotalDiscount,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseOrders po INNER JOIN
                     dbo.TbSuppliers sup ON po.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on po.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON po.OrganizationId = org.Id
		             where po.IsDeleted = 0 ");


            //VwPurchaseOrders
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwPurchaseOrders] as
            SELECT
			po.Id as Id,
            po.OrganizationId,
			po.WarehouseId,
            po.SupplierId,
            po.IssueDate, 
            po.DueDate,
            po.ReferenceCode,
            po.Description,
            po.Notes,
            po.SubTotal,
            po.TotalTax, 
            po.NetTotal,
            po.IsDeleted,
            po.CreatedDateUtc,
            po.Status,
            po.TotalDiscount,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode
            FROM     dbo.TbPurchaseOrders po INNER JOIN
                     dbo.TbSuppliers sup ON po.SupplierId = sup.Id
		             where po.IsDeleted = 0 ");


            //VwPurchaseReturnDetails
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwPurchaseReturnDetails] as
            SELECT 
			pr.Id,
            pr.OrganizationId,
			pr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            pr.SupplierId,
            pr.ReferenceCode,
			pr.ReturnDate,
            pr.Notes,
			pr.Reason,
            pr.SubTotal,
            pr.TotalTax, 
            pr.NetTotal,
			pr.AvailableBalance,
            pr.IsDeleted,
            pr.CreatedDateUtc,
            pr.Status,
            pr.TotalDiscount,
            sup.Name as SupplierName,
            sup.Phone as SupplierPhone,
            sup.Email as SupplierEmail,
            sup.ReferenceCode AS SupplierReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbPurchaseReturns pr INNER JOIN
                     dbo.TbSuppliers sup ON pr.SupplierId = sup.Id
					 INNER JOIN TbWarehouses w on pr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON pr.OrganizationId = org.Id
		             where pr.IsDeleted = 0 ");


            //VwPurchaseReturns
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwPurchaseReturns] as
            SELECT 
                pr.Id,
                pr.OrganizationId,
                pr.OriginalInvoiceId,
				pi.ReferenceCode as OriginalInvoiceRefCode,
				Pi.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
                pr.SupplierId,
                pr.WarehouseId,
                pr.Status, 
                pr.ReturnDate,
                pr.ReferenceCode,
                pr.Reason,
                pr.SubTotal,
                pr.TotalTax, 
                pr.TotalDiscount,
                pr.NetTotal,
                pr.AvailableBalance, 
                pr.IsDeleted,
                sup.Name AS SupplierName
            FROM dbo.TbPurchaseReturns pr
            INNER JOIN dbo.TbSuppliers sup 
                ON pr.SupplierId = sup.Id 
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pr.OriginalInvoiceId = pi.Id
            WHERE pr.IsDeleted = 0;");


            //VwSalesInvoiceDetails
            migrationBuilder.Sql(@"CREATE OR ALTER     VIEW [dbo].[VwSalesInvoiceDetails] AS
                SELECT 
			    si.Id,
                si.OrganizationId,
			    si.WarehouseId,
			    w.NameAr as WarehouseNameAr,
			    w.NameEn as WarehouseNameEn,
                si.CustomerId,
			    si.CustomerName,
			    si.CustomerVATNumber,
                si.IssueDate, 
                si.DueDate,
			    si.SupplyDate,
                si.ReferenceCode,
                si.Description,
                si.Notes,
                si.SubTotal,
                si.TotalTax, 
                si.NetTotal,
			    si.RemainingAmountToPay,
                si.IsDeleted,
                si.CreatedDateUtc,
                si.Status,
				si.PaymentStatus,
                si.TotalDiscount,
                cust.Phone as CustomerPhone,
                cust.Email as CustomerEmail,
                cust.ReferenceCode AS CustomerReferenceCode,
			     org.Name as OrganizationName,
			     org.District as OrganizationDistrict,
			     org.CommercialRegistrationNo,
			     org.VATNumber as OrganizationVATNumber, 
                 org.ImagePath as OrganizationImagePath
                FROM     dbo.TbSalesInvoices si INNER JOIN
                         dbo.TbCustomers cust ON si.CustomerId = cust.Id
					     INNER JOIN TbWarehouses w on si.WarehouseId = w.Id
					     INNER JOIN dbo.TbOrganizations org ON si.OrganizationId = org.Id
		                 where si.IsDeleted = 0 ");


            //VwSalesQuoteDetails
            migrationBuilder.Sql(@"CREATE OR ALTER   VIEW [dbo].[VwSalesQuoteDetails] AS
            SELECT 
			sq.Id,
            sq.OrganizationId,
			sq.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            sq.CustomerId,
			sq.CustomerName,
			sq.CustomerVATNumber,
            sq.IssueDate, 
            sq.DueDate,
            sq.ReferenceCode,
            sq.Description,
            sq.Notes,
            sq.SubTotal,
            sq.TotalTax, 
            sq.NetTotal,
            sq.IsDeleted,
            sq.CreatedDateUtc,
            sq.Status,
            sq.TotalDiscount,
            cust.Phone as CustomerPhone,
            cust.Email as CustomerEmail,
            cust.ReferenceCode AS CustomerReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbSalesQuotes sq INNER JOIN
                     dbo.TbCustomers cust ON sq.CustomerId = cust.Id
					 INNER JOIN TbWarehouses w on sq.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON sq.OrganizationId = org.Id
		             where sq.IsDeleted = 0 ");


            //VwSalesReturnDetails
            migrationBuilder.Sql(@"CREATE OR ALTER view  [dbo].[VwSalesReturnDetails] as
            SELECT 
			sr.Id,
            sr.OrganizationId,
			sr.WarehouseId,
			w.NameAr as WarehouseNameAr,
			w.NameEn as WarehouseNameEn,
            sr.CustomerId,
            sr.ReferenceCode,
			sr.ReturnDate,
            sr.Notes,
			sr.Reason,
            sr.SubTotal,
            sr.TotalTax, 
            sr.NetTotal,
			sr.AvailableBalance,
            sr.IsDeleted,
            sr.CreatedDateUtc,
            sr.Status,
            sr.TotalDiscount,
			sr.CustomerName,
			sr.CustomerVATNumber,
            cust.Phone as CustomerPhone,
            cust.Email as CustomerEmail,
            cust.ReferenceCode AS CustomerReferenceCode,
			 org.Name as OrganizationName,
			 org.District as OrganizationDistrict,
			 org.CommercialRegistrationNo,
			 org.VATNumber as OrganizationVATNumber, 
             org.ImagePath as OrganizationImagePath
            FROM     dbo.TbSalesReturns sr INNER JOIN
                     dbo.TbCustomers cust ON sr.CustomerId = cust.Id
					 INNER JOIN TbWarehouses w on sr.WarehouseId = w.Id
					 INNER JOIN dbo.TbOrganizations org ON sr.OrganizationId = org.Id
		             where sr.IsDeleted = 0 ");


            //VwSalesReturns
            migrationBuilder.Sql(@"CREATE OR ALTER VIEW [dbo].[VwSalesReturns] AS
            SELECT 
                sr.Id,
                sr.OrganizationId,
                sr.OriginalInvoiceId,
				si.ReferenceCode as OriginalInvoiceRefCode,
				si.RemainingAmountToPay as OriginalInvoiceRemainingToPay,
                sr.CustomerId,
                sr.WarehouseId,
                sr.Status, 
                sr.ReturnDate,
                sr.ReferenceCode,
                sr.Reason,
                sr.SubTotal,
                sr.TotalTax, 
                sr.TotalDiscount,
                sr.NetTotal,
                sr.AvailableBalance, 
                sr.IsDeleted,
                sr.CustomerName,
				sr.CustomerVATNumber
            FROM dbo.TbSalesReturns sr
			INNER JOIN dbo.TbSalesInvoices si
				ON sr.OriginalInvoiceId = si.Id
            WHERE sr.IsDeleted = 0;");


            //VwSupplierPaymentDetails
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwSupplierPaymentDetails] as
            SELECT 
                spv.Id              AS VoucherId,
                spv.OrganizationId,
                spv.AccountId,
                spv.ReferenceCode,
                spv.TotalAmount, 
                spv.PaymentDate,
                spv.Type,
                spv.IsDeleted,
                spv.Description,
                spv.PayOldFirst, 

                spvi.Id             AS VoucherItemId,
                spvi.PurchaseInvoiceId,
				pi.ReferenceCode as InvoiceReferenceCode,
                spvi.PaidAmount,

                ac.Code             AS AccountCode,
                ac.NameAr           AS AccountNameAr, 
                ac.NameEn           AS AccountNameEn
            FROM dbo.TbSupplierPaymentVouchers spv
            INNER JOIN dbo.TbSupplierPaymentVoucherItems spvi 
                ON spv.Id = spvi.VoucherId
			INNER JOIN dbo.TbPurchaseInvoices pi
				ON pi.Id = spvi.PurchaseInvoiceId
            INNER JOIN dbo.TbChartOfAccounts ac 
                ON spv.AccountId = ac.Id;");


            //VwSupplierPayments
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwSupplierPayments] as
                SELECT
                spv.Id AS VoucherId,
                spv.OrganizationId,
                spv.SupplierId,
                spv.AccountId, 
                spv.ReferenceCode,
                spv.TotalAmount,
                spv.PaymentDate,
                spv.Type,
                spv.IsDeleted, 
                spv.CreatedDateUtc,
                spv.Description,
                spv.PayOldFirst,
                sup.Name as SupplierName, 
                sup.Phone as SupplierPhone,
                sup.Email as SupplierEmail, 
                acc.Code as AccountCode,
                acc.NameAr as AccountNameAr,
                acc.NameEn as AccountNameEn
                FROM     dbo.TbSupplierPaymentVouchers  spv INNER JOIN
                                  dbo.TbSuppliers sup ON spv.SupplierId = sup.Id INNER JOIN
                                  dbo.TbChartOfAccounts acc ON spv.AccountId = acc.Id");


            //VwSupplierWithBalances
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwSupplierWithBalances] as
            SELECT 
            s.Id,
            s.OrganizationId,
            s.Name,
            s.ReferenceCode,
            s.Phone,
            s.Email,
            s.BusinessName,
            s.VATNumber,
            s.WebsiteUrl,
            s.IsDeleted,
            s.CreatedDateUtc,
            sb.Id AS SupplierBalanceId,
            sb.Balance
            FROM     dbo.TbSuppliers s INNER JOIN dbo.TbSupplierBalances sb
		             ON s.Id = sb.SupplierId
		             where s.IsDeleted = 0");

            //VwWarehouseInventories
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwWarehouseInventories]
            as
            SELECT dbo.TbWarehouses.Id AS WarehouseId,
            dbo.TbWarehouses.NameAr AS WarehousesNameAr,
            dbo.TbWarehouses.NameEn AS WarehousesNameEn,
            dbo.TbWarehouses.Address AS WarehousesAddress, 
            dbo.TbWarehouses.City AS WarehousesCity,
            dbo.TbWarehouses.IsDeleted,
            dbo.TbWarehouses.OrganizationId,
            dbo.TbChartOfAccounts.Id AS AccountId,
            dbo.TbChartOfAccounts.NameAr AS AccountNameAr, 
            dbo.TbChartOfAccounts.NameEn AS AccountNameEn,
            dbo.TbChartOfAccounts.Code AS AccountCode,
            dbo.TbChartOfAccounts.AccountNature,
            dbo.TbInventories.Id AS InventoryId,
            dbo.TbInventories.ProductId, 
            dbo.TbInventories.AvailableQuantity,
            dbo.TbInventories.OpeningBalance
            FROM     dbo.TbWarehouses INNER JOIN
                  dbo.TbInventories ON dbo.TbWarehouses.Id = dbo.TbInventories.WarehouseId INNER JOIN
                  dbo.TbChartOfAccounts ON dbo.TbWarehouses.AccountId = dbo.TbChartOfAccounts.Id");


            //VwWarehouseTransfers
            migrationBuilder.Sql(@"CREATE OR ALTER view [dbo].[VwWarehouseTransfers]   as
            select
            wt.Id as TransferId,
            wt.OrganizationId,
            wt.TransferNumber,
            wt.TransferDateUTC,
            wt.IsDeleted,
            wt.Status,
            wt.CreatedDateUtc,
            src.Id as SourceId,
            src.NameAr as SourceNameAr,
            src.NameEn as SourceNameEn,
            Dest.Id as DestinationId,
            dest.NameAr as DestinationNameAr,
            dest.NameEn as DestinationNameEn,
            u.Email as CreatedByEmail
            from TbWarehouseTransfers wt join
            TbWarehouses src on src.Id = wt.SourceId join
            TbWarehouses dest on dest.Id = wt.DestinationId join
            AspNetUsers u on wt.CreatedBy =  u.Id");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwChartOfAccounts]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwCustomerPaymentDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwCustomerPayments]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwCustomersWithBalances]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwInventoryCountDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwInventoryCounts]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwInventoryProducts]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwInventoryTransactions]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwJournalEntries]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwProducts]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseInvoiceDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseInvoices]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseOrderDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseOrders]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseReturnDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwPurchaseReturns]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSalesInvoiceDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSalesQuoteDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSalesReturnDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSalesReturns]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSupplierPaymentDetails]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSupplierPayments]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwSupplierWithBalances]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwWarehouseInventories]");
            migrationBuilder.Sql("DROP VIEW IF EXISTS [dbo].[VwWarehouseTransfers]");

        }
    }
}
