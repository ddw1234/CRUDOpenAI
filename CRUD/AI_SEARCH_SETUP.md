# AI-Powered Natural Language Search Integration

This document explains how to use the new OpenAI-integrated search feature in your CRUD application.

## Setup Instructions

### 1. Configure OpenAI API Key

Update your `appsettings.json` file with your OpenAI API key:

```json
"OpenAI": {
  "ApiKey": "sk-your-actual-api-key-here",
  "Model": "gpt-3.5-turbo"
}
```

**To get your API key:**
- Visit https://platform.openai.com/
- Sign up or log in
- Go to API Keys section
- Create a new secret key
- Copy it to your appsettings.json

### 2. New Endpoint

**POST** `/api/crudapplication/SearchWithAI`

### 3. Request Format

Send a POST request with the following body:

```json
{
  "naturalLanguageQuery": "Show all records having Age more than 21"
}
```

### 4. Response Format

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

2. **OpenAI Processing**: The system sends the query to OpenAI's GPT model with a prompt that instructs it to:
   - Convert natural language to SQL WHERE clause
   - Use the correct column names (Age, UserName, ID)
   - Return only the WHERE clause without the SELECT/WHERE keywords

3. **SQL Execution**: The generated SQL WHERE clause is executed against the database

4. **Results Return**: Matching records are returned to the user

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

### New Classes Created

1. **AISearchRequest.cs** - Request model for natural language queries
2. **AISearchSL.cs** - Service layer for AI integration
3. **IAISearchSL.cs** - Interface for AI search service
4. **AISearchRL.cs** - Repository layer for custom SQL queries
5. **IAISearchRL.cs** - Interface for AI search repository

### Architecture

```
Controller (SearchWithAI endpoint)
    ?
IAISearchSL (Service Layer)
    ? (converts NL to SQL)
    ? OpenAI API Call
    ? (receives WHERE clause)
    ?
IAISearchRL (Repository Layer)
    ? (executes custom query)
    ? Database
    ? (returns results)
    ?
Controller Response
```

## Security Considerations

?? **Important Security Notes:**

1. **API Key Protection:**
   - Never commit your actual API key to version control
   - Use environment variables or Azure Key Vault in production
   - Keep your API key private

2. **SQL Injection Prevention:**
   - The system uses parameterized queries where possible
   - OpenAI prompt is designed to restrict SQL generation to WHERE clauses only
   - Always validate and test generated queries in development first

3. **Cost Management:**
   - OpenAI API calls are metered
   - Monitor your usage and set billing limits
   - Consider caching for frequently asked queries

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

## Troubleshooting

### Issue: "Invalid API Key"
- Verify your API key in appsettings.json is correct
- Check if your OpenAI account has active billing

### Issue: "No data found"
- The query may not match any records
- Try a simpler query first
- Check your database has sample data

### Issue: "The type or namespace name 'ChatMessage' could not be found"
- Ensure OpenAI NuGet package is installed: `dotnet add package OpenAI`
- Clean and rebuild the solution

## Configuration Reference

```json
"OpenAI": {
  "ApiKey": "your-api-key-here",
  "Model": "gpt-3.5-turbo"
}
```

**Supported Models:**
- `gpt-3.5-turbo` (faster, cheaper, recommended for this use case)
- `gpt-4` (more powerful, slower, more expensive)
- `gpt-4-turbo` (balanced option)

## Future Enhancements

Potential improvements you could consider:

1. **Query Validation**: Add validation of generated SQL before execution
2. **Query Caching**: Cache frequent queries for faster response
3. **Audit Logging**: Log all natural language queries for audit trails
4. **Advanced Filters**: Support JOIN queries for multiple tables
5. **Error Recovery**: Implement retry logic for API failures
6. **Rate Limiting**: Implement rate limiting to control API costs

## Support and References

- OpenAI API Documentation: https://platform.openai.com/docs
- OpenAI .NET Library: https://github.com/openai/openai-dotnet
