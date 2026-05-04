using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using TicketFrontend.DTOs;

namespace TicketFrontend.Services;

public class TicketMessageService
{
    private readonly HttpClient _httpClient;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    public TicketMessageService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<TicketMessageReadDto?> CreateAsync(TicketMessageCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "ticketMessages",
            dto,
            JsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Create failed: {response.StatusCode} - {error}");
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TicketMessageReadDto>(JsonOptions);
    }

    public async Task<TicketMessageReadDto?> GetSingleTicketMessageAsync(int id)
    {
        var ticketMessage = await _httpClient.GetFromJsonAsync<TicketMessageReadDto>(
            $"ticketMessages/{id}",
            JsonOptions
        );

        return ticketMessage;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"ticketMessages/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
        {
            return true;
        }

        var error = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Delete failed: {response.StatusCode} - {error}");
        return false;
    }

}