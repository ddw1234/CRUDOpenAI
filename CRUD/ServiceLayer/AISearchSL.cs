using CRUD.CommonLayer.Models;
using CRUD.RepositoryLayer;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;
using System;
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
                // Generate SQL WHERE clause from natural language query using OpenAI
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
                string apiKey = _configuration["OpenAI:ApiKey"];
                string model = _configuration["OpenAI:Model"] ?? "gpt-3.5-turbo";

                ChatClient client = new ChatClient(model, apiKey);

                string systemPrompt = @"You are an SQL query generator for a database table called 'CrudOperationTable' with columns: ID (int), UserName (nvarchar), Age (int).
Convert natural language queries into SQL WHERE clauses only. 
Return ONLY the WHERE clause content without the 'WHERE' keyword. 
For example:
- User says: 'Show all records having Age more than 21'
- You respond: 'Age > 21'
- User says: 'Find all users named John'
- You respond: 'UserName = 'John''

If the query has no filtering conditions, return an empty string.";

                var messages = new ChatMessage[]
                {
                    new UserChatMessage(systemPrompt + "\n\nUser query: " + naturalLanguageQuery)
                };

                ChatCompletion completion = await client.CompleteChatAsync(messages);

                string whereClause = completion.Content[0].Text.Trim();
                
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
    }
}
