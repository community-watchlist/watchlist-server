using Domain.Titles;
using Domain.Titles.Properties;

namespace Tests.Data.Titles;

public static class TitlePropertiesTestData
{
    public static TitleProperties FirstTestTitleProperties(TitleId titleId) => TitleProperties.New(
        id: TitlePropertiesId.New(),
        titleId: titleId,
        slug: "kusuriya-no-hitorigoto-3rd-season",
        scoreAverage: 8.9f,
        scoreCount: 563,
        null
    );
}