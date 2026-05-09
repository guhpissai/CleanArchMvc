using Microsoft.EntityFrameworkCore.Migrations;

namespace CleanArchMvc.InfraData.Migrations
{
    public partial class SeedProducts : Migration
    {
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Caderno escolar', 'Caderno 100 fôlhas', 7.45, 50, 'caderno.jpeg', 1)");

            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Estojo escolar', 'Estojo escolar cinza', 5.65, 70, 'estojo.jpeg', 1)");

            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Lápis HB', 'Lápis grafite HB tradicional', 1.50, 200, 'lapis.jpeg', 1)");

            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Borracha branca', 'Borracha escolar macia', 2.00, 150, 'borracha.jpeg', 1)");

            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Apontador', 'Apontador simples com depósito', 3.25, 120, 'apontador.jpeg', 1)");

            mb.Sql("INSERT INTO Products(Name, Description, Price, Stock, Image, CategoryId)" +
            "VALUES('Caneta azul', 'Caneta esferográfica azul', 2.75, 180, 'caneta.jpeg', 1)");
        }

        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("DELETE FROM Products");
        }
    }
}
