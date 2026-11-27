namespace Bison.Core.DTOs;

public class ObservationDTO
{
    public int ID { get; set; }
    public string Username { get; set; } = "";
    public string Text { get; set; } = "";
    public long PubDate { get; set; }
    public int? PictureId { get; set; }
    public string? PictureLicense { get; set; }
}
