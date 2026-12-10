using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GLMS.Api.Models;

namespace GLMS.Tests
{
    public class ContractsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ContractsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetContracts_Returns200_AndNotNull()
        {
            var response = await _client.GetAsync("/api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<Contract>>();
            Assert.NotNull(contracts);
        }

        [Fact]
        public async Task GetContracts_Returns_SeededData()
        {
            var response = await _client.GetAsync("/api/contracts");
            var contracts = await response.Content.ReadFromJsonAsync<List<Contract>>();

            Assert.NotNull(contracts);
            Assert.True(contracts.Count >= 2);
        }

        [Fact]
        public async Task GetContractById_Returns200_ForValidId()
        {
            var response = await _client.GetAsync("/api/contracts/1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contract = await response.Content.ReadFromJsonAsync<Contract>();
            Assert.NotNull(contract);
            Assert.Equal(1, contract.Id);
        }

        [Fact]
        public async Task GetContractById_Returns404_ForInvalidId()
        {
            var response = await _client.GetAsync("/api/contracts/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostContract_Returns201_AndContractIsCreated()
        {
            var newContract = new Contract
            {
                ClientId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddYears(1),
                Status = ContractStatus.Active,
                ServiceLevel = "Standard",
                SignedAgreementPath = "new.pdf"
            };

            var postResponse = await _client.PostAsJsonAsync("/api/contracts", newContract);

            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

            var created = await postResponse.Content.ReadFromJsonAsync<Contract>();
            Assert.NotNull(created);

            var getResponse = await _client.GetAsync($"/api/contracts/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }

        [Fact]
        public async Task PatchContractStatus_Returns204_ForValidId()
        {
            var content = new StringContent(
                JsonSerializer.Serialize("Expired"),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PatchAsync("/api/contracts/1/status", content);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task PatchContractStatus_Returns404_ForInvalidId()
        {
            var content = new StringContent(
                JsonSerializer.Serialize("Expired"),
                Encoding.UTF8,
                "application/json");

            var response = await _client.PatchAsync("/api/contracts/9999/status", content);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetContracts_FilterByStatus_ReturnsCorrectResults()
        {
            var response = await _client.GetAsync("/api/contracts?status=Active");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await response.Content.ReadFromJsonAsync<List<Contract>>();
            Assert.NotNull(contracts);
            Assert.All(contracts, c => Assert.Equal(ContractStatus.Active, c.Status));
        }
    }
}