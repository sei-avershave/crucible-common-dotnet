// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace Crucible.Common.Testing.Extensions;

public static class SerializationExtensions
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static StringContent ToJsonBody<T>(this T obj) where T : class
    {
        return new StringContent(
            JsonSerializer.Serialize(obj, DefaultOptions),
            Encoding.UTF8,
            MediaTypeNames.Application.Json);
    }

    public static async Task<T?> DeserializeResponseAs<T>(this Task<HttpResponseMessage> responseTask) where T : class
    {
        var response = await responseTask;
        response.EnsureSuccessStatusCode();

        var rawResponse = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<T>(rawResponse, DefaultOptions);
    }

    public static async Task<T?> DeserializeResponseAs<T>(this HttpResponseMessage response) where T : class
    {
        var rawResponse = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(rawResponse, DefaultOptions);
    }
}
