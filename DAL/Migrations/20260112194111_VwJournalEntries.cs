using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class VwJournalEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER VIEW VwJournalEntries AS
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
    je.IsDeleted
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS VwJournalEntries");
        }
    }
}
