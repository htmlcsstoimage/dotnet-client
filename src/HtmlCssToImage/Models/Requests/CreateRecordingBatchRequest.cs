namespace HtmlCssToImage.Models.Requests;

/// <summary>Creates a recording for every variation using optional shared defaults.</summary>
public class CreateRecordingBatchRequest<T> where T : ICreateRecordingRequestBase
{
    /// <summary>Recording settings inherited by every variation.</summary>
    public T? DefaultOptions { get; set; }
    /// <summary>Recording variations in response order.</summary>
    public List<T> Variations { get; set; } = [];
}
