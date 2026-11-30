using Slugify;

namespace Application.Common.Helpers.Slugs;

public static class SlugGenerator
{
    private static readonly SlugHelper Helper = new(new SlugHelperConfiguration());

    public static string Generate(string value)
    {
        return Helper.GenerateSlug(value);
    }
}