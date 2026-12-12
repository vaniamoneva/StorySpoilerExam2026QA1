using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoiler2026.DTO;
using StorySpoiler2026.DTO;
using System.Net;
using System.Text.Json;

namespace StorySpoiler2026
{
    [TestFixture]
    public class StorySpoilerTests
    {
        private RestClient client;
        private static string? createdStoryId;
        private const string baseUrl = "http://144.91.123.158:100";

        [OneTimeSetUp]
        public void Setup()
        {
            string token = GetJwtToken("lale111", "lale111");

            var options = new RestClientOptions(baseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        private string GetJwtToken(string username, string password)
        {
            var loginClient = new RestClient(baseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { userName = username, password = password });

            var response = loginClient.Execute(request);
            var json = JsonSerializer.Deserialize<JsonElement>(response.Content!);

            return json.GetProperty("accessToken").GetString() ?? string.Empty;
        }

        [Test, Order(1)]
        public void CreateStory_WithRequiredFields_ShouldReturnCreated()
        {
            var story = new StoryDTO
            {
                Title = "New Test Story",
                Description = "Test story description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(story);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

            var data = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(data?.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(data?.Msg, Is.EqualTo("Successfully created!"));

            createdStoryId = data!.StoryId;
        }

        [Test, Order(2)]
        public void EditStory_CreatedStory_ShouldReturnOk()
        {
            var editedStory = new StoryDTO
            {
                Title = "Edited Test Story",
                Description = "Edited test story description",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{createdStoryId}", Method.Put);
            request.AddJsonBody(editedStory);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var data = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(data?.Msg, Is.EqualTo("Successfully edited"));
        }

        [Test, Order(3)]
        public void GetAllStories_ShouldReturnNonEmptyList()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var stories = JsonSerializer.Deserialize<List<object>>(response.Content!);
            Assert.That(stories, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(4)]
        public void DeleteStory_CreatedStory_ShouldReturnOk()
        {
            var request = new RestRequest($"/api/Story/Delete/{createdStoryId}", Method.Delete);
            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var data = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(data?.Msg, Is.EqualTo("Deleted successfully!"));
        }

        [Test, Order(5)]
        public void CreateStory_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var incompleteStory = new StoryDTO
            {
                Title = "",
                Description = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(incompleteStory);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void EditStory_NonExistingId_ShouldReturnNotFound()
        {
            string fakeId = "non-existing-id-12345";
            var story = new StoryDTO
            {
                Title = "Non-existing Story",
                Description = "Trying to edit non-existing story",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{fakeId}", Method.Put);
            request.AddJsonBody(story);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            var data = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(data?.Msg, Is.EqualTo("No spoilers..."));
        }

        [Test, Order(7)]
        public void DeleteStory_NonExistingId_ShouldReturnBadRequest()
        {
            string fakeId = "non-existing-id-12345";
            var request = new RestRequest($"/api/Story/Delete/{fakeId}", Method.Delete);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            var data = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content!);
            Assert.That(data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }
    }
}
