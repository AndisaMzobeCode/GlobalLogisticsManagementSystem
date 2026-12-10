using System.Net;
using System.Net.Http.Json;
using GLMS.Api.Models;

namespace GLMS.Tests
{
    public class ServiceRequestsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ServiceRequestsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetServiceRequests_Returns200_AndNotNull()
        {
            var response = await _client.GetAsync("/api/servicerequests");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var requests = await response.Content.ReadFromJsonAsync<List<ServiceRequest>>();
            Assert.NotNull(requests);
        }

        [Fact]
        public async Task GetServiceRequestById_Returns200_ForValidId()
        {
            var response = await _client.GetAsync("/api/servicerequests/1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var request = await response.Content.ReadFromJsonAsync<ServiceRequest>();
            Assert.NotNull(request);
            Assert.Equal(1, request.Id);
        }

        [Fact]
        public async Task GetServiceRequestById_Returns404_ForInvalidId()
        {
            var response = await _client.GetAsync("/api/servicerequests/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostServiceRequest_Returns201_AndIsCreated()
        {
        var newRequest = new
        {
        ContractId = 1,
        Description = "Integration test request",
        CostUSD = 200,
        CostZAR = 3700,
        Status = 0
        };

        var postResponse = await _client.PostAsJsonAsync("/api/servicerequests", newRequest);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<ServiceRequest>();
        Assert.NotNull(created);

        var getResponse = await _client.GetAsync($"/api/servicerequests/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }
        [Fact]
        public async Task GetServiceRequests_FilterByContractId_ReturnsCorrectResults()
        {
            var response = await _client.GetAsync("/api/servicerequests?contractId=1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var requests = await response.Content.ReadFromJsonAsync<List<ServiceRequest>>();
            Assert.NotNull(requests);
            Assert.All(requests, r => Assert.Equal(1, r.ContractId));
        }
    }
}