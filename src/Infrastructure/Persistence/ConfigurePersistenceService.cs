using Application.Common.Interfaces.Queries.Episodes;
using Application.Common.Interfaces.Integrations.Titles.Anime;
using Application.Common.Interfaces.Integrations.Titles.Movies;
using Application.Common.Interfaces.Queries.Episodes;
using Application.Common.Interfaces.Queries.Genres;
using Application.Common.Interfaces.Queries.Languages;
using Application.Common.Interfaces.Queries.Titles;
using Application.Common.Interfaces.Queries.Users;
using Application.Common.Interfaces.Queries.Watchlists;
using Application.Common.Interfaces.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Common.Interfaces.Repositories.Users;
using Application.Common.Interfaces.Repositories.Watchlists;
using Infrastructure.Persistence.Repositories.Episodes;
using Application.Common.Interfaces.Repositories.Genres;
using Application.Common.Interfaces.Repositories.Titles;
using Application.Common.Interfaces.Repositories.Users;
using Application.Common.Interfaces.Repositories.Watchlists;
using Infrastructure.Integrations.Jikan;
using Infrastructure.Integrations.TMDB;
using Infrastructure.Persistence.Repositories.Episodes;
using Infrastructure.Persistence.Repositories.Genres;
using Infrastructure.Persistence.Repositories.Languages;
using Infrastructure.Persistence.Repositories.Titles;
using Infrastructure.Persistence.Repositories.Users;
using Infrastructure.Persistence.Repositories.Watchlists;
using Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(
                dataSource,
                builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .ConfigureWarnings(warnings =>
            {
                warnings.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning);
                warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
            }));

        services.AddScoped<LanguageSeeder>();
        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddRepositories();
        services.AddProviders();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<LanguageRepository>();
        services.AddScoped<ILanguageQueries>(provider => provider.GetRequiredService<LanguageRepository>());

        services.AddScoped<UserRepository>();
        services.AddScoped<IUserQueries>(provider => provider.GetRequiredService<UserRepository>());
        services.AddScoped<IUserRepository>(provider => provider.GetRequiredService<UserRepository>());

        services.AddScoped<UserPictureRepository>();
        services.AddScoped<IUserPictureRepository>(provider => provider.GetRequiredService<UserPictureRepository>());

        services.AddScoped<UserBannerRepository>();
        services.AddScoped<IUserBannerRepository>(provider => provider.GetRequiredService<UserBannerRepository>());

        services.AddScoped<WatchlistRepository>();
        services.AddScoped<IWatchlistQueries>(provider => provider.GetRequiredService<WatchlistRepository>());
        services.AddScoped<IWatchlistRepository>(provider => provider.GetRequiredService<WatchlistRepository>());

        services.AddScoped<TitleRepository>();
        services.AddScoped<ITitleQueries>(provider => provider.GetRequiredService<TitleRepository>());
        services.AddScoped<ITitleRepository>(provider => provider.GetRequiredService<TitleRepository>());

        services.AddScoped<TitlePropertiesRepository>();
        services.AddScoped<ITitlePropertiesQueries>(provider => provider.GetRequiredService<TitlePropertiesRepository>());
        services.AddScoped<ITitlePropertiesRepository>(provider => provider.GetRequiredService<TitlePropertiesRepository>());
        
        services.AddScoped<TitlePosterRepository>();
        services.AddScoped<ITitlePosterRepository>(provider => provider.GetRequiredService<TitlePosterRepository>());
        
        services.AddScoped<TitleGenreRepository>();
        services.AddScoped<ITitleGenreRepository>(provider => provider.GetRequiredService<TitleGenreRepository>());
        
        services.AddScoped<EpisodeRepository>();
        services.AddScoped<IEpisodeQueries>(provider => provider.GetRequiredService<EpisodeRepository>());
        services.AddScoped<IEpisodeRepository>(provider => provider.GetRequiredService<EpisodeRepository>());
        
        services.AddScoped<EpisodePropertiesRepository>();
        services.AddScoped<IEpisodePropertiesQueries>(provider => provider.GetRequiredService<EpisodePropertiesRepository>());
        services.AddScoped<IEpisodePropertiesRepository>(provider => provider.GetRequiredService<EpisodePropertiesRepository>());
        
        services.AddScoped<GenreRepository>();
        services.AddScoped<IGenreQueries>(provider => provider.GetRequiredService<GenreRepository>());
        services.AddScoped<IGenreRepository>(provider => provider.GetRequiredService<GenreRepository>());
        
        services.AddScoped<WatchlistItemRepository>();
        services.AddScoped<IWatchlistItemQueries>(provider => provider.GetRequiredService<WatchlistItemRepository>());
        services.AddScoped<IWatchlistItemRepository>(provider => provider.GetRequiredService<WatchlistItemRepository>());

        services.AddScoped<WatchlistBannerRepository>();
        services.AddScoped<IWatchlistBannerRepository>(provider => provider.GetRequiredService<WatchlistBannerRepository>());
        
        services.AddScoped<UserScoreTitleRepository>();
        services.AddScoped<IUserScoreTitleQueries>(provider => provider.GetRequiredService<UserScoreTitleRepository>());
        services.AddScoped<IUserScoreTitleRepository>(provider => provider.GetRequiredService<UserScoreTitleRepository>());
        
        services.AddScoped<UserScoreEpisodeRepository>();
        services.AddScoped<IUserScoreEpisodeQueries>(provider => provider.GetRequiredService<UserScoreEpisodeRepository>());
        services.AddScoped<IUserScoreEpisodeRepository>(provider => provider.GetRequiredService<UserScoreEpisodeRepository>());

        services.AddScoped<TitleRepository>();
        services.AddScoped<ITitleQueries>(provider => provider.GetRequiredService<TitleRepository>());
        services.AddScoped<ITitleRepository>(provider => provider.GetRequiredService<TitleRepository>());

        services.AddScoped<EpisodeRepository>();
        services.AddScoped<IEpisodeQueries>(provider => provider.GetRequiredService<EpisodeRepository>());
        services.AddScoped<IEpisodeRepository>(provider => provider.GetRequiredService<EpisodeRepository>());
        
        //TODO add future repositories
    }

    private static void AddProviders(this IServiceCollection services)
    {
        services.AddScoped<JikanAnimeProvider>();
        services.AddScoped<IAnimeProvider>(provider => provider.GetRequiredService<JikanAnimeProvider>());
        
        services.AddScoped<TmdbMovieProvider>();
        services.AddScoped<IMovieProvider>(provider => provider.GetRequiredService<TmdbMovieProvider>());
    }
}