namespace Zemlya.Data.Models;

public enum ObjectStatus
{
    Draft,
    Review,
    Published
}

public class HeritageObject
{
    public int Id { get; set; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int BlockId { get; set; }
    public int DistrictId { get; set; }
    public string ShortText { get; set; } = string.Empty;
    public string FullText { get; set; } = string.Empty;
    public string MainImagePath { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public ObjectStatus Status { get; set; }
    public DateTime? PublishedAt { get; set; }
}