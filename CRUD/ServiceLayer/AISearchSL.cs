using CRUD.CommonLayer.Models;
using CRUD.RepositoryLayer;
using Microsoft.Extensions.Configuration;
using RestSharp;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace CRUD.ServiceLayer
{
    public class AISearchSL : IAISearchSL
    {
        private readonly IAISearchRL _aiSearchRL;
        private readonly IConfiguration _configuration;

        public AISearchSL(IAISearchRL aiSearchRL, IConfiguration configuration)
        {
            _aiSearchRL = aiSearchRL;
            _configuration = configuration;
        }

        public async Task<AISearchResponse> SearchWithNaturalLanguage(AISearchRequest request)
        {
            try
            {
                // Generate SQL WHERE clause from natural language query using Groq
                string whereClause = await GenerateWhereClauseFromNaturalLanguage(request.NaturalLanguageQuery);

                // Execute the generated query
                AISearchResponse response = await _aiSearchRL.SearchByCustomQuery(whereClause);

                return response;
            }
            catch (Exception ex)
            {
                return new AISearchResponse
                {
                    IsSuccess = false,
                    Message = "Exception Message : " + ex.Message
                };
            }
        }

        private async Task<string> GenerateWhereClauseFromNaturalLanguage(string naturalLanguageQuery)
        {
            try
            {
                string apiKey = _configuration["Groq:ApiKey"];
                string model = _configuration["Groq:Model"] ?? "mixtral-8x7b-32768";
                string apiUrl = _configuration["Groq:ApiUrl"] ?? "https://api.groq.com/openai/v1/chat/completions";

                string systemPrompt = @"You are an SQL query generator for a database table called 'CrudOperationTable' with columns: ID (int), UserName (nvarchar), Age (int).
Convert natural language queries into SQL WHERE clauses only. 
Return ONLY the WHERE clause content without the 'WHERE' keyword. 
For example:
- User says: 'Show all records having Age more than 21'
- You respond: 'Age > 21'
- User says: 'Find all users named John'
- You respond: 'UserName = 'John''

If the query has no filtering conditions, return an empty string.";

                var client = new RestClient(apiUrl);
                var request = new RestRequest("", Method.Post);
                request.AddHeader("Authorization", $"Bearer {apiKey}");
                request.AddHeader("Content-Type", "application/json");

                var payload = new
                {
                    model = model,
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = naturalLanguageQuery }
                    },
                    temperature = 0.7,
                    max_tokens = 100
                };

                request.AddJsonBody(payload);

                var response = await client.ExecuteAsync(request);

                if (!response.IsSuccessful)
                {
                    throw new Exception($"Groq API Error: {response.StatusCode} - {response.Content}");
                }

                string whereClause = ExtractContentFromGroqResponse(response.Content);

                // Remove 'WHERE' keyword if it was included
                if (whereClause.StartsWith("WHERE ", StringComparison.OrdinalIgnoreCase))
                {
                    whereClause = whereClause.Substring(6).Trim();
                }

                return whereClause;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating SQL where clause: {ex.Message}");
            }
        }

        private string ExtractContentFromGroqResponse(string jsonResponse)
        {
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
                {
                    var root = doc.RootElement;
                    var choices = root.GetProperty("choices");
                    var message = choices[0].GetProperty("message");
                    var content = message.GetProperty("content").GetString();
                    return content?.Trim() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error parsing Groq response: {ex.Message}");
            }
        }
    }
}
