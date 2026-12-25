using System.Net.Http.Headers;
using PaymentProviders.Api.Revolut.Models;

namespace PaymentProviders.Api.Revolut.Services;

public sealed partial class DisputesService
{
	/// <summary>
	/// Upload a single piece of dispute evidence. The returned ID is what <see cref="ChallengeAsync"/> refers to.
	/// </summary>
	public async Task<RevolutResponse<DisputeEvidence>> UploadEvidenceAsync(string disputeId, RevolutFile file, RevolutRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		var part = new StreamContent(file.Content);
		part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? MediaType(file.FileName));
		var form = new MultipartFormDataContent { { part, "file", file.FileName } };

		var request = new HttpRequestMessage(HttpMethod.Post, $"api/disputes/{Uri.EscapeDataString(disputeId)}/evidences") { Content = form };
		return await _transport.SendRequestAsync<DisputeEvidence>("default", request, requestOptions, cancellationToken).ConfigureAwait(false);
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".pdf" => "application/pdf",
		".png" => "image/png",
		".jpg" or ".jpeg" => "image/jpeg",
		_ => "application/octet-stream"
	};
}
