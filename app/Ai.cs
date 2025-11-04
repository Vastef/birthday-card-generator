using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using generatorPDF;
using System.Text.RegularExpressions;
using generatorPDF;

namespace AIgenerate;
public static class AIHelper
{
    private static readonly HttpClient client = new HttpClient { BaseAddress = new Uri("http://<IP-OF-OLLAMA>:11434") };

    public static async Task AI(string prmpt)
    {
        // Get user input for the query
        string prompt = prmpt;

 
        string model = "gemma3:1b"; 
        var requestBody = new
        {
            model = model,
            prompt = prompt,
            stream = false
        };
        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        try
        {
            // Send the POST request to the Ollama API
            HttpResponseMessage response = await client.PostAsync("/api/generate", content);
            if (response.IsSuccessStatusCode)
            {

                string responseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JsonSerializer.Deserialize<JsonElement>(responseBody);
                var nonJsonResponse = jsonResponse.GetProperty("response").GetString();
                var extracted = ExtractQuotedText(nonJsonResponse);
                Console.WriteLine(nonJsonResponse);
                BirthdayCardGenerator.GeneratePDF(nonJsonResponse, "Vasil");
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine("Error in communication with the API.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error occurred: " + ex.Message);
        }
    }
    static string ExtractQuotedText(string text)
    {
        // Match anything between regular or curly quotes
        var match = Regex.Match(text, "[\"“”](.*?)[\"“”]", RegexOptions.Singleline);
        return match.Success ? match.Groups[1].Value.Trim() : string.Empty;
    }
}