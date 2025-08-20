using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Recipe.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "Description", "IsFavourite", "Title" },
                values: new object[,]
                {
                    { 1, "A classic Italian pasta dish with a rich meat sauce.", false, "Spaghetti Bolognese" },
                    { 2, "A spicy and flavorful chicken dish with aromatic spices.", false, "Chicken Curry" },
                    { 3, "A quick and healthy vegetable dish with a mix of colorful veggies.", false, "Vegetable Stir Fry" },
                    { 4, "Delicious tacos filled with seasoned beef and fresh toppings.", false, "Beef Tacos" }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name", "Quantity", "RecipeId", "Unit" },
                values: new object[,]
                {
                    { -16, "Taco Shells", "8-10 pieces", 4, "" },
                    { -15, "Ground Beef for Tacos", "250", 4, "grams" },
                    { -14, "Ginger", "1", 3, "inch" },
                    { -13, "Garlic", "2", 3, "cloves" },
                    { -12, "Soy Sauce", "50", 3, "ml" },
                    { -11, "Mixed Vegetables", "300", 3, "grams" },
                    { -10, "Garlic", "3", 2, "cloves" },
                    { -9, "Onion", "1", 2, "piece" },
                    { -8, "Coconut Milk", "400", 2, "ml" },
                    { -7, "Curry Powder", "2", 2, "tablespoons" },
                    { -6, "Chicken", "500", 2, "grams" },
                    { -5, "Garlic", "2", 1, "cloves" },
                    { -4, "Onion", "1", 1, "piece" },
                    { -3, "Tomato Sauce", "150", 1, "ml" },
                    { -2, "Ground Beef", "300", 1, "grams" },
                    { -1, "Spaghetti", "200", 1, "grams" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -16);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -15);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -14);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -13);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -12);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -11);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -10);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -9);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -8);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -6);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -5);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -4);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -3);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: -1);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
