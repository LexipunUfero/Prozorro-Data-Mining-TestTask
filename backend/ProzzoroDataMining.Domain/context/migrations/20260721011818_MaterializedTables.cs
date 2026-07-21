using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProzzoroDataMining.Domain.context.migrations
{
    /// <inheritdoc />
    public partial class MaterializedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                                 CREATE MATERIALIZED VIEW "TopSuppliers" AS 
                                 SELECT supplier."Id" AS "Id",
                                 supplier."Name" AS "Name", 
                                 SUM(tender_sums.total_sum) AS "Sum" 
                                 FROM "TenderXSupplier" txs 
                                 JOIN "Suppliers" supplier ON supplier."Id" = txs."SupplierId" 
                                 JOIN ( 
                                 SELECT "TenderId", SUM("Amount") as total_sum 
                                 FROM "Contracts" 
                                 WHERE "Currency" = 'UAH'
                                 GROUP BY "TenderId" 
                                 ) tender_sums ON tender_sums."TenderId" = txs."TenderId" 
                                 GROUP BY  supplier."Id", supplier."Name";
                                 CREATE UNIQUE INDEX ON "TopSuppliers"("Id");
                                 """
                                 );
            
            migrationBuilder.Sql("""
                                 CREATE MATERIALIZED VIEW "TopCustomers" AS
                                 SELECT customer."Id" AS "Id",
                                 customer."Name" AS "Name",
                                 SUM(contract."Amount") AS "Sum"
                                 FROM "Contracts" contract
                                 JOIN "Tenders" tender ON tender."Id" = contract."TenderId"
                                 JOIN "Customers" customer ON customer."Id" = tender."CustomerId"
                                 WHERE contract."Currency" = 'UAH'
                                 GROUP BY customer."Id", customer."Name";
                                 CREATE UNIQUE INDEX ON "TopCustomers"("Id");
                                 """);
            
            migrationBuilder.Sql("""
                                 CREATE MATERIALIZED VIEW "TotalEconomy" AS
                                 SELECT
                                 SUM(tender."Budget" - COALESCE(contract_sums."Sum", 0)) AS "TotalSum"
                                 FROM "Tenders" tender
                                 LEFT JOIN (
                                 SELECT "TenderId", SUM("Amount") as "Sum"
                                 FROM "Contracts"
                                 WHERE "Currency" = 'UAH'
                                 GROUP BY "TenderId"
                                 ) contract_sums ON contract_sums."TenderId" = tender."Id"
                                 WHERE tender."BudgetCurrency" = 'UAH'
                                 """
                                );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS \"TopCustomers\";");
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS \"TopSuppliers\";");
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS \"TotalEconomy\";");
        }
    }
}
