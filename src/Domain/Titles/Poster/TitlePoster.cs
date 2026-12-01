namespace Domain.Titles.Poster;

public class TitlePoster
{
    public TitlePosterId Id  { get; }
    public TitleId TitleId { get; private set; }
    public string OriginalFileName { get; private set; }

    public string FilePath => $"data/posters/{Id}.jpg";
    public Title? Title { get; } = null;

    private TitlePoster(
        TitlePosterId id,
        TitleId titleId,
        string originalFileName)
    {
        Id = id;
        TitleId = titleId;
        OriginalFileName = originalFileName;
    }

    public static TitlePoster New(
        TitlePosterId id,
        TitleId titleId,
        string originalFilename)
    => new(id, titleId, originalFilename);

    public void Update(
        string originalFilename)
    {
        OriginalFileName = originalFilename;
    }
}