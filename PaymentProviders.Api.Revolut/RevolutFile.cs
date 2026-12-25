namespace PaymentProviders.Api.Revolut;

/// <summary>A file sent to Revolut. Dispute evidence is a PDF, PNG or JPEG file of at most 10 MB.</summary>
public class RevolutFile
{
	public RevolutFile(Stream content, string fileName, string? contentType = null)
	{
		Content = content ?? throw new ArgumentNullException(nameof(content));
		FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
		ContentType = contentType;
	}

	public Stream Content { get; }

	public string FileName { get; }

	/// <summary>Media type; guessed from the file extension when not set.</summary>
	public string? ContentType { get; }
}
