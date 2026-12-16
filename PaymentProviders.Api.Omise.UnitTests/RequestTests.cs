using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Omise.Models;

namespace PaymentProviders.Api.Omise.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheSecretKeyAsBasicUserName()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.GetAsync("chrg_test_1");

		var request = stub.Requests.Single();
		Assert.That(request.Headers.Authorization!.Parameter,
			Is.EqualTo(Convert.ToBase64String(Encoding.UTF8.GetBytes("skey_test_1:"))));
		Assert.That(request.RequestUri!.Host, Is.EqualTo("api.omise.co"));
		Assert.That(request.RequestUri.AbsolutePath, Is.EqualTo("/charges/chrg_test_1"));
	}

	[Test]
	public async Task DocumentIsUploadedAsAMultipartFile()
	{
		var stub = new StubHandler();

		await stub.Client().Documents.CreateAsync("dspt_test_1", new MemoryStream(new byte[] { 1, 2, 3 }), "evidence.png", "image/png");

		var request = stub.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/disputes/dspt_test_1/documents"));
		Assert.That(request.Content!.Headers.ContentType!.MediaType, Is.EqualTo("multipart/form-data"));
	}

	[Test]
	public async Task TokenCallsGoToTheVaultWithThePublicKey()
	{
		var stub = new StubHandler();

		await stub.Client().Tokens.CreateAsync(new TokensCreateRequest
		{
			Card = new TokensCreateRequestCard { Name = "Jane Doe", Number = "4242424242424242" }
		});

		var request = stub.Requests.Single();
		Assert.That(request.RequestUri!.Host, Is.EqualTo("vault.omise.co"));
		Assert.That(request.Headers.Authorization!.Parameter,
			Is.EqualTo(Convert.ToBase64String(Encoding.UTF8.GetBytes("pkey_test_1:"))));
		var card = JObject.Parse(stub.Bodies.Single())["card"]!;
		Assert.That((string?)card["number"], Is.EqualTo("4242424242424242"));
	}

	[Test]
	public async Task TokenCallsFallBackToTheSecretKey()
	{
		var stub = new StubHandler();
		var client = new OmiseApiClient(new OmiseApiSettings { SecretKey = "skey_test_1" }, innerHandler: stub);

		await client.Tokens.GetAsync("tokn_test_1");

		Assert.That(stub.Requests.Single().Headers.Authorization!.Parameter,
			Is.EqualTo(Convert.ToBase64String(Encoding.UTF8.GetBytes("skey_test_1:"))));
	}

	[Test]
	public async Task CreatesAChargeAsJson()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.CreateAsync(new ChargesCreateRequest
		{
			Amount = 10000, Currency = "THB", Card = "tokn_test_1", RefId = "order-1",
			Metadata = new Dictionary<string, object> { ["answer"] = 42 }
		});

		var request = stub.Requests.Single();
		Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
		Assert.That(stub.ContentTypes.Single(), Does.StartWith("application/json"));
		var body = JObject.Parse(stub.Bodies.Single());
		Assert.That((long)body["amount"]!, Is.EqualTo(10000));
		Assert.That((string?)body["ref_id"], Is.EqualTo("order-1"));
		Assert.That((int)body["metadata"]!["answer"]!, Is.EqualTo(42));
	}

	[Test]
	public async Task ListOptionsBecomeQueryParameters()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.ListAsync(new ChargesListOptions { Limit = 5, Offset = 10, Order = "reverse_chronological" });

		var query = stub.Requests.Single().RequestUri!.Query;
		Assert.That(query, Does.Contain("limit=5").And.Contain("offset=10").And.Contain("order=reverse_chronological"));
	}

	[Test]
	public async Task SendsTheApiVersionOfTheSettingsAndOfTheCall()
	{
		var stub = new StubHandler();
		var client = new OmiseApiClient(new OmiseApiSettings { SecretKey = "skey_test_1", ApiVersion = "2019-05-29" }, innerHandler: stub);

		await client.Balance.GetAsync();
		await client.Balance.GetAsync(new OmiseRequestOptions { ApiVersion = "2017-11-02" });

		Assert.That(stub.Requests[0].Header("Omise-Version"), Is.EqualTo("2019-05-29"));
		Assert.That(stub.Requests[1].Header("Omise-Version"), Is.EqualTo("2017-11-02"));
	}

	[Test]
	public async Task ParsesTheErrorObject()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.NotFound,
			"{\"object\":\"error\",\"location\":\"https://www.omise.co/api-errors#not-found\",\"code\":\"not_found\",\"message\":\"charge missing was not found\"}"));

		var result = await stub.Client().Charges.GetAsync("missing");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
		Assert.That(result.Error!.Code, Is.EqualTo("not_found"));
		Assert.That(result.Error.Message, Is.EqualTo("charge missing was not found"));
	}

	[Test]
	public async Task ReadsACharge()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK,
			"{\"object\":\"charge\",\"id\":\"chrg_test_1\",\"amount\":10000,\"currency\":\"THB\",\"status\":\"successful\",\"refunds\":{\"object\":\"list\",\"total\":1,\"data\":[{\"object\":\"refund\",\"id\":\"rfnd_test_1\",\"amount\":500}]}}"));

		var result = await stub.Client().Charges.GetAsync("chrg_test_1");

		Assert.That(result.Value!.Id, Is.EqualTo("chrg_test_1"));
		Assert.That(result.Value.Amount, Is.EqualTo(10000));
		Assert.That(result.Value.Refunds!.Data!.Single().Id, Is.EqualTo("rfnd_test_1"));
	}

	[Test]
	public void RequiresASecretKey()
	{
		Assert.Throws<ArgumentException>(() => OmiseApiClient.Create(""));
	}
}
