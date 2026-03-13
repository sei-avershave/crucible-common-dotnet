// Copyright 2025 Carnegie Mellon University. All Rights Reserved.
// Released under a MIT (SEI)-style license. See LICENSE.md in the project root for license information.

using System.Net;

namespace Crucible.Common.Testing.Extensions;

public static class AssertionExtensions
{
    public static async Task<bool> IsEmpty(this HttpContent content)
    {
        var bytesContent = await content.ReadAsByteArrayAsync();
        return bytesContent.Length == 0;
    }

    public static void ShouldHaveStatusCode(this HttpResponseMessage response, HttpStatusCode expectedStatusCode)
    {
        if (response.StatusCode != expectedStatusCode)
        {
            throw new CrucibleTestAssertionException(
                $"Expected status code {expectedStatusCode} but got {response.StatusCode}");
        }
    }
}
