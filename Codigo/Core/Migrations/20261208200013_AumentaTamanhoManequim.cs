using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class AumentaTamanhoManequim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "tamanho",
                table: "manequim",
                type: "varchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(2)",
                oldMaxLength: 2);

            migrationBuilder.Sql(@"
                INSERT INTO manequim (tamanho, descricao)
                SELECT 'GG', 'GRANDE GRANDE'
                WHERE NOT EXISTS (SELECT 1 FROM manequim WHERE tamanho = 'GG');");

            migrationBuilder.Sql(@"
                INSERT INTO manequim (tamanho, descricao)
                SELECT 'EXG', 'EXTRA EXTRA GRANDE'
                WHERE NOT EXISTS (SELECT 1 FROM manequim WHERE tamanho = 'EXG');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM manequim WHERE tamanho IN ('GG', 'EXG') AND id NOT IN (SELECT idManequim FROM pessoa) AND id NOT IN (SELECT idManequim FROM movimentacaofigurino) AND id NOT IN (SELECT idManequim FROM figurinomanequim);");

            migrationBuilder.AlterColumn<string>(
                name: "tamanho",
                table: "manequim",
                type: "varchar(2)",
                maxLength: 2,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(3)",
                oldMaxLength: 3);
        }
    }
}
