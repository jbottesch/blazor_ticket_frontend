using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;
using TicketFrontend.DTOs;

namespace TicketFrontend.Services;

public class TicketService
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

    public TicketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TicketReadDto>> GetTicketsAsync(string ticketQueryParams)
    {
        var tickets = await _httpClient.GetFromJsonAsync<List<TicketReadDto>>(
            $"tickets?{ticketQueryParams}",
            JsonOptions);

        return tickets ?? [];
    }

    public async Task<TicketReadDto?> CreateAsync(TicketCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "tickets",
            dto,
            JsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Create failed: {response.StatusCode} - {error}");
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TicketReadDto>(JsonOptions);
    }

    public async Task<TicketReadDto?> GetSingleTicketAsync(int id)
    {
        var ticket = await _httpClient.GetFromJsonAsync<TicketReadDto>(
            $"tickets/{id}",
            JsonOptions
        );

        return ticket;
    }

    public async Task<TicketReadDto?> UpdateAsync(int id, TicketUpdateDto dto)
    {
        var response = await _httpClient.PatchAsJsonAsync(
            $"tickets/{id}",
            dto,
            JsonOptions);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Update failed: {response.StatusCode} - {error}");
            return null;
        }

        return await response.Content.ReadFromJsonAsync<TicketReadDto>(JsonOptions);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"tickets/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NoContent)
        {
            return true;
        }

        var error = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Delete failed: {response.StatusCode} - {error}");
        return false;
    }

}