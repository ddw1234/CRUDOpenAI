# Groq API Integration for Natural Language Search

This document explains how to use the Groq API-integrated search feature in your CRUD application.

## Setup Instructions

### 1. Get Groq API Key

**Steps:**
1. Visit https://console.groq.com
2. Sign up for a free account
3. Navigate to API Keys section
4. Create a new API key
5. Copy the key to your `appsettings.json`

### 2. Configure Groq API Key

Update your `appsettings.json` file with your Groq API key:

```json
"Groq": {
  "ApiKey": "gsk_your-actual-api-key-here",
  "Model": "mixtral-8x7b-32768",
  "ApiUrl": "https://api.groq.com/openai/v1/chat/completions"
}
```

### 3. New Endpoint

**POST** `/api/crudapplication/SearchWithAI`

### 4. Request Format

Send a POST request with the following body:

```json
{
  "naturalLanguageQuery": "Show all records having Age more than 21"
}
```

### 5. Response Format

```json
{
  "isSuccess": true,
  "message": "Successful",
  "results": [
    {
      "userID": 1,
      "userName": "John Doe",
      "age": 25
    },
    {
      "userID": 2,
      "userName": "Jane Smith",
      "age": 30
    }
  ]
}
```

## How It Works

1. **Natural Language Input**: User sends a query in plain English (e.g., "Show all records having Age more than 21")

2. **Groq Processing**: The system sends the request to Groq API with:
   - System prompt that instructs the model to convert natural language to SQL WHERE clauses
   - User query
   - Model: `mixtral-8x7b-32768` (free, fast, and powerful)

3. **SQL Generation**: Groq generates the appropriate SQL WHERE clause

4. **SQL Execution**: The generated SQL WHERE clause is executed against the database

5. **Results Return**: Matching records are returned to the user

## Why Groq?

? **Free Tier** - No credit card required, generous free API calls  
? **Fast** - Extremely fast inference times  
? **Powerful Models** - Mixtral-8x7b, Llama models available  
? **Cost-Effective** - Much cheaper than OpenAI for equivalent performance  
? **OpenAI Compatible API** - Drop-in replacement with same message format  
? **No Rate Limits on Free Tier** - Unlimited requests (within fair use)  

## Available Models

| Model | Description | Speed | Quality |
|-------|-------------|-------|---------|
| `mixtral-8x7b-32768` | Powerful MoE model | ? Fast | ????? |
| `llama2-70b-4096` | Large language model | ?? Medium | ???? |
| `llama-3-70b-8192` | Latest Llama 3 | ?? Medium | ????? |

**Recommended:** `mixtral-8x7b-32768` (default)

## Example Use Cases

### Example 1: Age-based Filter
**Query:** `"Show all records having Age more than 21"`
**Generated SQL:** `Age > 21`
**Result:** All users older than 21

### Example 2: Name-based Filter
**Query:** `"Find all users named John"`
**Generated SQL:** `UserName = 'John'`
**Result:** All users with UserName "John"

### Example 3: Complex Filter
**Query:** `"Show users with age between 20 and 30 named Alice"`
**Generated SQL:** `Age BETWEEN 20 AND 30 AND UserName = 'Alice'`
**Result:** Users matching both conditions

### Example 4: No Filter
**Query:** `"Show all users"`
**Generated SQL:** (empty string)
**Result:** All records from the table

## Implementation Details

### Architecture

```
Controller (SearchWithAI endpoint)
    ?
IAISearchSL (Service Layer)
    ? (converts NL to SQL)
    ? Groq API Call (via RestSharp)
    ? (receives WHERE clause)
    ?
IAISearchRL (Repository Layer)
    ? (executes custom query)
    ? Database
    ? (returns results)
    ?
Controller Response
```

### Key Changes from OpenAI

1. **Library**: Changed from `OpenAI` package to `RestSharp` for HTTP calls
2. **API Endpoint**: Uses Groq's OpenAI-compatible API endpoint
3. **Configuration**: Updated `appsettings.json` with Groq settings
4. **Request/Response**: Manual JSON serialization/deserialization with `JsonDocument`

## Testing the Feature

### Using Postman

1. Create a new POST request
2. URL: `http://localhost:5000/api/crudapplication/SearchWithAI`
3. Body (JSON):
   ```json
   {
     "naturalLanguageQuery": "Show all records having Age more than 21"
   }
   ```
4. Click Send

### Using cURL

```bash
curl -X POST http://localhost:5000/api/crudapplication/SearchWithAI \
  -H "Content-Type: application/json" \
  -d "{\"naturalLanguageQuery\": \"Show all records having Age more than 21\"}"
```

### Using C# HttpClient

```csharp
using var client = new HttpClient();
var request = new { naturalLanguageQuery = "Show all records having Age more than 21" };
var json = JsonSerializer.Serialize(request);
var content = new StringContent(json, Encoding.UTF8, "application/json");
var response = await client.PostAsync("http://localhost:5000/api/crudapplication/SearchWithAI", content);
var result = await response.Content.ReadAsStringAsync();
```

## Troubleshooting

### Issue: "Invalid API Key"
```
Error: Groq API Error: 401
```
- Verify your API key in `appsettings.json` is correct
- Ensure the key hasn't been revoked in the Groq console
- Check you're using the full key without any extra spaces

### Issue: "Rate limit exceeded"
```
Error: Groq API Error: 429
```
- Groq free tier has rate limits
- Wait a few seconds before retrying
- Consider implementing exponential backoff retry logic

### Issue: "Model not found"
```
Error: Groq API Error: 404
```
- Verify the model name in `appsettings.json` is correct
- Check https://console.groq.com/keys for available models

### Issue: "No data found"
- The query may not match any records in your database
- Check your database has sample data
- Try a simpler query first
- Check the generated SQL in the error message (if available)

## Configuration Reference

```json
"Groq": {
  "ApiKey": "gsk_your-api-key-here",
  "Model": "mixtral-8x7b-32768",
  "ApiUrl": "https://api.groq.com/openai/v1/chat/completions"
}
```

## Performance Tips

1. **Caching**: Cache frequently used queries to reduce API calls
2. **Rate Limiting**: Implement client-side rate limiting
3. **Error Handling**: Add retry logic with exponential backoff
4. **Monitoring**: Log all queries for debugging and analysis
5. **Timeouts**: Set reasonable timeout values for API calls

## Cost Comparison

| Provider | Free Tier | Pricing | Speed |
|----------|-----------|---------|-------|
| **Groq** | ? Yes, Unlimited* | $0.05-0.38/MTok | ??? Fastest |
| OpenAI | ? No | $0.50-2.00/MTok | ?? Medium |
| Anthropic | ? No | $0.80-2.40/MTok | ? Slower |

*Fair use limits apply

## Future Enhancements

Potential improvements you could consider:

1. **Query Validation**: Validate generated SQL before execution
2. **Query Caching**: Cache frequent queries for faster response
3. **Audit Logging**: Log all natural language queries
4. **Advanced Filters**: Support JOIN queries for multiple tables
5. **Error Recovery**: Implement exponential backoff retry logic
6. **Response Streaming**: Stream long query results
7. **Query Optimization**: Optimize generated SQL for better performance
8. **Multi-language Support**: Support queries in different languages

## Security Considerations

?? **Important Security Notes:**

1. **API Key Protection:**
   - Never commit your actual API key to version control
   - Use environment variables or Azure Key Vault in production
   - Use `appsettings.Development.json` locally, exclude from git

2. **SQL Injection Prevention:**
   - The system constrains SQL generation to WHERE clauses only
   - Always validate generated queries in development
   - Consider adding a whitelist of allowed operations

3. **Request Validation:**
   - Validate input query length
   - Implement rate limiting per user/IP
   - Log suspicious queries

## Support and References

- Groq Console: https://console.groq.com
- Groq API Documentation: https://console.groq.com/docs
- RestSharp Documentation: https://restsharp.dev/
- Model Cards: https://console.groq.com/docs/models

## Migration from OpenAI

If you were previously using OpenAI, here's what changed:

1. **Package**: `OpenAI` ? `RestSharp`
2. **Config Key**: `OpenAI:ApiKey` ? `Groq:ApiKey`
3. **API Method**: Native OpenAI SDK ? REST API calls
4. **Response Parsing**: SDK objects ? JsonDocument parsing
5. **Cost**: ~$10-20/month ? Free tier

All endpoint URLs and request/response formats remain the same!
