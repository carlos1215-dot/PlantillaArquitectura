using System.Net.Http.Json;


namespace PlantillaArquitectura.FrontEnd.Application.ApiClients;

public sealed class BackendApiClient : IBackendApiClient
{
    private readonly HttpClient _httpClient;

    public BackendApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

   
}

