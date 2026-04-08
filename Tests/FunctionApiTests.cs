using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

public class FunctionApiTests
{
    private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri("http://localhost:7071") };

    [Theory]
    [InlineData("/api/peliculas/1")]
    [InlineData("/api/cine/1")]
    [InlineData("/api/peliculas/42")]
    [InlineData("/api/cualquiera?valor=hola")]
    [InlineData("/api/otrocosa?dato=prueba")]
    [InlineData("/api/cines")]
    public async Task Endpoint_Returns_ResponseAndBodyWhenSuccess(string path)
    {
        var res = await _client.GetAsync(path);
        
        Assert.True(res.IsSuccessStatusCode || res.StatusCode == HttpStatusCode.NotFound);
        var content = await res.Content.ReadAsStringAsync();
        if (res.IsSuccessStatusCode)
        {
            Assert.False(string.IsNullOrWhiteSpace(content));
        }
    }
}