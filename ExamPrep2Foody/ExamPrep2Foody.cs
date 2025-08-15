using ExamPrep2Foody.Models;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace ExamPrep2Foody
{
  [TestFixture]
  public class FoodyTests
  {
     private RestClient client;
     private string createdFoodId;
     //your link here
     private const string baseUrl = "http://softuni-qa-loadbalancer-2137572849.eu-north-1.elb.amazonaws.com:86";

     [OneTimeSetUp]
     public void Setup()
     {
     // your credentials
        string token = GetJwtToken("testUser2332", "123456789");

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

        request.AddJsonBody(new { username, password });

        var response = loginClient.Execute(request);

        var json = JsonSerializer.Deserialize<JsonElement>(response.Content);

        return json.GetProperty("accessToken").GetString() ?? string.Empty;

     }

     //Assert examples

     //Example for status code
     // Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

     //Example for Message
     // Assert.That(response.Content, Does.Contain("No food revues..."));



     //Change names of all tests

     [Test, Order(1)]
     public void CreateFood_ShouldReturnCreated()
     {
        var newFood = new
        {
            Name = "First test food",
            Description = "This is a test food entry.",
            Url = ""
        };
        
            var request = new RestRequest("/api/Food/Create",Method.Post);
            request.AddJsonBody(newFood);
            var response = client.Execute(request);
            var createdFoodResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);
                
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Content, Does.Contain("foodId"));

            createdFoodId = createdFoodResponse.GetProperty("foodId").GetString() ?? string.Empty;
            Assert.That(createdFoodId, Is.Not.Null.And.Not.Empty, "Food Id should not be null or empty.");

     }

     [Test, Order(2)]

     public void EditFoodTitle_ShouldReturnOk()
     {
            var editRequest = new[] 
            {
                new { path = "/name", op = "replace", value = "Edited Food Name" }
            };
            var request = new RestRequest($"/api/Food/Edit/{createdFoodId}",Method.Patch);
            request.AddJsonBody(editRequest);
            var response = client.Execute(request);
            var editedResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.That(response.StatusCode,Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("Successfully edited"));

                
     }

     [Test, Order(3)]

     public void GetAllFoods_ShouldReturnList()
     {
            var request = new RestRequest("/api/Food/All",Method.Get);
            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content,Is.Not.Empty);
     }

     [Test, Order(4)]

     public void DeleteFood_ShoudReturnOk()
     {
            var delRequest = new RestRequest($"/api/Food/Delete/{createdFoodId}", Method.Delete);
            var response = client.Execute(delRequest);
            
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("Deleted successfully!"));
        }

     [Test, Order(5)]

     public void CreateFood_WithoutRequiredFields_ShouldReturnBadRequest()
     {
            var newFoodTwo = new { };
            var request = new RestRequest("/api/Food/Create", Method.Post);
            request.AddJsonBody(newFoodTwo);
            var response = client.Execute(request);
            var createdFoodResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.That(response.StatusCode,Is.EqualTo(HttpStatusCode.BadRequest));
        }


     [Test, Order(6)]

     public void EditNonExistingFood_ShouldReturnNotFound()
     {
            var fakeFoodId = "93482";
            var editRequest = new[]
            {
                new { path = "/name", op = "replace", value = "Edited Food Name" }
            };
            var request = new RestRequest($"/api/Food/Edit/{fakeFoodId}", Method.Patch);
            request.AddJsonBody(editRequest);
            var response = client.Execute(request);
            var editedResponse = JsonSerializer.Deserialize<JsonElement>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Content, Does.Contain("No food revues..."));
        }

     [Test, Order(7)]

     public void DeleteNonExistingFood_ShouldReturnBadRequest()
     {
            var fakeFoodId = "93482";
            var delRequest = new RestRequest($"/api/Food/Delete/{fakeFoodId}", Method.Delete);
            var response = client.Execute(delRequest);

            Assert.That(response.StatusCode , Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content, Does.Contain("Unable to delete this food revue!"));
        }

     [OneTimeTearDown]
     public void Cleanup()
     {
         client?.Dispose();
     }
  }
}