using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDeleteBehaviours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_episode_translation_episode_id",
                table: "episode_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_episode_translation_language_code",
                table: "episode_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_episodes_title_id",
                table: "episodes");

            migrationBuilder.DropForeignKey(
                name: "fk_genre_translation_genre_id",
                table: "genre_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_genre_translation_language_code",
                table: "genre_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_title_poster_title_id",
                table: "title_posters");

            migrationBuilder.DropForeignKey(
                name: "fk_title_translation_language_code",
                table: "title_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_title_translation_title_id",
                table: "title_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_watchlist_items_title_id",
                table: "watchlist_items");

            migrationBuilder.AlterColumn<string>(
                name: "overview",
                table: "titles",
                type: "varchar(2048)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2047)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_episode_translation_episode_id",
                table: "episode_translations",
                column: "episode_id",
                principalTable: "episodes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_episode_translation_language_code",
                table: "episode_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_episodes_title_id",
                table: "episodes",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_genre_translation_genre_id",
                table: "genre_translations",
                column: "genre_id",
                principalTable: "genres",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_genre_translation_language_code",
                table: "genre_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_title_poster_title_id",
                table: "title_posters",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_title_translation_language_code",
                table: "title_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_title_translation_title_id",
                table: "title_translations",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_watchlist_items_title_id",
                table: "watchlist_items",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_episode_translation_episode_id",
                table: "episode_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_episode_translation_language_code",
                table: "episode_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_episodes_title_id",
                table: "episodes");

            migrationBuilder.DropForeignKey(
                name: "fk_genre_translation_genre_id",
                table: "genre_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_genre_translation_language_code",
                table: "genre_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_title_poster_title_id",
                table: "title_posters");

            migrationBuilder.DropForeignKey(
                name: "fk_title_translation_language_code",
                table: "title_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_title_translation_title_id",
                table: "title_translations");

            migrationBuilder.DropForeignKey(
                name: "fk_watchlist_items_title_id",
                table: "watchlist_items");

            migrationBuilder.AlterColumn<string>(
                name: "overview",
                table: "titles",
                type: "varchar(2047)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(2048)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_episode_translation_episode_id",
                table: "episode_translations",
                column: "episode_id",
                principalTable: "episodes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_episode_translation_language_code",
                table: "episode_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_episodes_title_id",
                table: "episodes",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_genre_translation_genre_id",
                table: "genre_translations",
                column: "genre_id",
                principalTable: "genres",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_genre_translation_language_code",
                table: "genre_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_title_poster_title_id",
                table: "title_posters",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_title_translation_language_code",
                table: "title_translations",
                column: "language_code",
                principalTable: "languages",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_title_translation_title_id",
                table: "title_translations",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_watchlist_items_title_id",
                table: "watchlist_items",
                column: "title_id",
                principalTable: "titles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
