using System.Text;
using Newtonsoft.Json;

namespace ClaimAIValidator.Services;

public class GitHubAIService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public GitHubAIService(IConfiguration configuration)
    {
        _configuration = configuration;
        _httpClient = new HttpClient();
    }

    public async Task<string> AnalyzeClaim(string pdfText)
    {
        var token = _configuration["GitHubAI:Token"];

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");

        var requestBody = new
        {
            messages = new[]
            {
                new
                {
                    role = "system",


                    content =@"content = @""
You are an insurance claim validation system.

Analyze the uploaded claim document.

Extract the following information if available:

- Policy Number
- Customer Name
- Claim Date
- Hospital Name

If a value is not found, return an empty string.

Business Rule:
If all four fields are present, recommendation = """"Approve"""".
If any field is missing, recommendation = """"Review"""".

Return ONLY valid JSON.
Do not use markdown.
Do not use ```json.
Do not add explanations.

Example:

{
  """"policyNumber"""": """"POL123456"""",
  """"customerName"""": """"Rahul Sharma"""",
  """"claimDate"""": """"15 May 2026"""",
  """"hospitalName"""": """"City Care Hospital"""",
  """"recommendation"""": """"Approve""""
}
"";"
                                                                            

//                    content = @"You are an insurance claim validation system.

//Analyze the claim document.

//Determine whether the following information exists:

//- Policy Number
//- Customer Name
//- Claim Date
//- Hospital Name

//Business Rules:

//1. If ALL four fields are present:
//   Recommendation = ""Approve""

//2. If ANY one field is missing:
//   Recommendation = ""Review""

//Return ONLY valid JSON.

//{
//  ""policyNumberFound"": true,
//  ""customerNameFound"": true,
//  ""claimDateFound"": true,
//  ""hospitalNameFound"": true,
//  ""recommendation"": ""Approve""
//}"



                },
                new
                {
                    role = "user",
                    content = pdfText
                }
            },
            temperature = 0.1,
            max_tokens = 300,
            model = "gpt-4o-mini"
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync(
            "https://models.inference.ai.azure.com/chat/completions",
            content);

        var result = await response.Content.ReadAsStringAsync();

        dynamic apiResponse = JsonConvert.DeserializeObject(result);

        string aiJson =
     apiResponse.choices[0].message.content.ToString();

        aiJson = aiJson.Replace("```json", "");
        aiJson = aiJson.Replace("```", "");
        aiJson = aiJson.Trim();

        return aiJson;
      
    }
}