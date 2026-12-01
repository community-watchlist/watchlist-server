using Slugify;

namespace Application.Common.Helpers.Slugs;

public static class SlugGenerator
{
    private static readonly SlugHelper Helper = new(new SlugHelperConfiguration());

    public static string Generate(string value)
    {
        return Helper.GenerateSlug(value);
    }

    public static string GenerateWithNumber(string value, IReadOnlyList<string> existingSlugs)
    {
        var slug = Helper.GenerateSlug(value);
        
        if (existingSlugs.Count == 0)
        {
            return slug;
        }
        
        int count = 1;
        while (existingSlugs.Contains(slug))
        {
            slug = slug.TrimEnd('-');
            if (slug.EndsWith($"-{count - 1}"))
            {
                slug = slug.Substring(0, slug.LastIndexOf('-'));
            }
            slug += $"-{count}";
            
            count++;
        }

        return slug;
    }
}