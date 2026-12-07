using Domain.Genres;

namespace Tests.Data.Genres;

public static class GenresTestData
{
    public static Genre FirstTestGenre() => Genre.New(
        id: GenreId.New(),
        originalName: "Action");
    
    public static Genre SecondTestGenre() => Genre.New(
        id: GenreId.New(),
        originalName: "Drama");
}