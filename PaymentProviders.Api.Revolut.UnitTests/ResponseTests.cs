using System.Net;
using System.Text;

namespace PaymentProviders.Api.Revolut.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheResult()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"""{"id":"order-1","state":"completed","amount":500,"created_at":"2026-01-02T03:04:05.123456Z"}"""));

		var response = await stub.Client().Orders.GetAsync("order-1");

		Assert.That(response.IsSuccess, Is.True);
		Assert.That(response.Value!.Id, Is.EqualTo("order-1"));
		Assert.That(response.Value.CreatedAt, Is.EqualTo("2026-01-02T03:04:05.123456Z"));
	}

	[Test]
	public async Task ReportsTheErrorWithoutThrowing()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.NotFound,
			"""{"code":"not_found","message":"Order was not found","timestamp":1721050063886}"""));

		var response = await stub.Client().Orders.GetAsync("order-1");

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.Value, Is.Null);
		Assert.That(response.Error!.Code, Is.EqualTo("not_found"));
		Assert.That(response.Error.Message, Is.EqualTo("Order was not found"));
		Assert.That(response.Error.Timestamp, Is.EqualTo(1721050063886));
	}

	[Test]
	public async Task KeepsTheTextOfAnUnexpectedError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent("upstream") });

		var response = await stub.Client().Orders.GetAsync("order-1");

		Assert.That(response.Error!.Message, Is.EqualTo("upstream"));
	}

	[Test]
	public async Task ReturnsAReportFileAsBytes()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent("id,amount\n1,500\n", Encoding.UTF8, "text/csv")
		});

		var response = await stub.Client().ReportRuns.DownloadFileAsync("run-1");

		Assert.That(Encoding.UTF8.GetString(response.Value!), Is.EqualTo("id,amount\n1,500\n"));
	}
}
