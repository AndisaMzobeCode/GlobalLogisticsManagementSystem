using System.Net;
using System.Net.Http.Json;
using GLMS.Api.Models;

namespace GLMS.Tests
{
    public class ClientsIntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ClientsIntegrationTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetClients_Returns200_AndNotNull()
        {
            var response = await _client.GetAsync("/api/clients");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var clients = await response.Content.ReadFromJsonAsync<List<Client>>();
            Assert.NotNull(clients);
        }

        [Fact]
        public async Task GetClients_Returns_SeededData()
        {
            var response = await _client.GetAsync("/api/clients");
            var clients = await response.Content.ReadFromJsonAsync<List<Client>>();

            Assert.NotNull(clients);
            Assert.True(clients.Count >= 2);
        }

        [Fact]
        public async Task GetClientById_Returns200_ForValidId()
        {
            var response = await _client.GetAsync("/api/clients/1");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var client = await response.Content.ReadFromJsonAsync<Client>();
            Assert.NotNull(client);
            Assert.Equal("Test Client A", client.Name);
        }

        [Fact]
        public async Task GetClientById_Returns404_ForInvalidId()
        {
            var response = await _client.GetAsync("/api/clients/9999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostClient_Returns201_AndClientIsCreated()
        {
            var newClient = new Client
            {
                Name = "New Integration Client",
                ContactDetails = "new@client.com",
                Region = "KwaZulu-Natal"
            };

            var postResponse = await _client.PostAsJsonAsync("/api/clients", newClient);

            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

            var created = await postResponse.Content.ReadFromJsonAsync<Client>();
            Assert.NotNull(created);

            var getResponse = await _client.GetAsync($"/api/clients/{created.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }
    }
}