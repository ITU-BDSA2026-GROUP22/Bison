// What the pages show for one observation
public record ObservationViewModel(
    int ID,
    string Author,
    string Message,
    string Timestamp,
    int? PictureId = null,
    string? PictureLicense = null
);
