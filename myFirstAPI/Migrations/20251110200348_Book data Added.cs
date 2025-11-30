using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace myFirstAPI.Migrations
{
    /// <inheritdoc />
    public partial class BookdataAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "ID", "Author", "Title", "YearPublished" },
                values: new object[,]
                {
                    { 1, "J.R.R. Tolkien", "The Hobbit", 1937 },
                    { 2, "F. Scott Fitzgerald", "The Great Gatsby", 1925 },
                    { 3, "Frank Herbert", "Dune", 1965 },
                    { 4, "J.D. Salinger", "The Catcher in the Rye", 1951 },
                    { 5, "Aldous Huxley", "Brave New World", 1932 },
                    { 6, "J.R.R. Tolkien", "The Lord of the Rings", 1954 },
                    { 7, "Harper Lee", "To Kill a Mockingbird", 1960 },
                    { 8, "George Orwell", "1984", 1949 },
                    { 9, "Jane Austen", "Pride and Prejudice", 1813 },
                    { 10, "J.K. Rowling", "Harry Potter and the Philosopher's Stone", 1997 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 10);
        }
    }
}
