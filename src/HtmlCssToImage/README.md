# [HTML/CSS to Image](https://htmlcsstoimage.com/) 
## .NET / C# Client

![HCTI Logo](https://raw.githubusercontent.com/HtmlCssToImage/dotnet-client/main/logo-180x180.png)


This package provides a .NET client for the HTML/CSS to Image API, allowing you to generate images and video recordings from HTML/CSS content or URLs directly from your .NET applications.

[![NuGet Version](https://img.shields.io/nuget/v/htmlcsstoimage)](https://www.nuget.org/packages/HtmlCssToImage)

## Getting Started

### Installation

Add the package to your project:

```bash
dotnet add package HtmlCssToImage
```

## Configuration

Creating a new instance of the `HtmlCssToImageClient`:

```csharp
var options = new HtmlCssToImageOptions("api-id", "api-key");
var http = new HttpClient();
var client = new HtmlCssToImageClient(http, options);
```

To use the default `HCTI_API_ID` and `HCTI_API_KEY` environment variables:

```csharp
var options = HtmlCssToImageOptions.FromEnvironmentVariables();
var http = new HttpClient();
var client = new HtmlCssToImageClient(http, options);
```

You can pass different environment variable names when needed:

```csharp
var options = HtmlCssToImageOptions.FromEnvironmentVariables(
    "MY_HCTI_API_ID",
    "MY_HCTI_API_KEY");
```

If you're using ASP.NET Core or similar frameworks supporting Microsoft DI, check out the [HtmlCssToImage.DependencyInjection Package Docs](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage.DependencyInjection/README.md) for how to inject the client into your application.

## Response Shape

Most client methods that call the HCTI API return an [`ApiResult<T>`](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage/Models/Results/ApiResult.cs). Signed URL helpers return a `string` instead because they do not make an HTTP request.

An `ApiResult<T>` provides:

- `Response`: The typed response body when the request succeeds.
- `ErrorDetails`: The typed API error when the request fails.
- `Success` and `StatusCode`: A quick way to inspect the outcome.
- `HttpResponseMessage`: The raw HTTP response for advanced cases.

The raw `HttpResponseMessage` is included so you can inspect response headers, the originating `RequestMessage`, the HTTP version, reason phrase, and other transport-level details that are not part of the typed response.

`ApiResult<T>` owns that raw response, along with its originating `RequestMessage`, and implements `IDisposable`. Use `using` or `using var` for every result so the underlying request, response, and content are released promptly.

## Creating Recordings

Use `CreateRecordingAsync` with `CreateHtmlCssRecordingRequest` or `CreateUrlRecordingRequest` to record HTML/CSS or a public webpage as MP4, WebM, or GIF:

```csharp
using HtmlCssToImage.Models.Recordings;
using HtmlCssToImage.Models.Requests;

using var recording = await client.CreateRecordingAsync(new CreateUrlRecordingRequest
{
    Url = "https://example.com",
    ViewportWidth = 1280,
    ViewportHeight = 720,
    DurationMs = 10000,
    Actions = [new RecordingSimpleScrollAction()],
    Output = new() { Format = RecordingFormat.Mp4 }
});

if (recording.Success)
{
    // Embed or request this URL directly; it returns the recording once it's ready.
    Console.WriteLine(recording.Response.RecordingUrl);

    // Optional: check the current status in a workflow.
    using var status = await client.FetchRecordingStatusAsync(recording.Response.Id);
    if (status.Success)
    {
        Console.WriteLine(status.Response.Status);
    }
}
```

For animated HTML, use `new CreateHtmlCssRecordingRequest { Html = "<h1>Hello</h1>", Css = "...", DurationMs = 3000 }` with the same method. Both request types share browser settings, triggers, timeline actions, and output options. Optional settings use the API defaults.

For an MP4 or WebM soundtrack, set `Audio` to `new RecordingAssetAudio { AssetId = "YOUR_ASSET_ID", DelayMs = 500 }` or `new RecordingUrlAudio { Url = "https://cdn.example.com/audio/intro.mp3" }` on either recording request. [Audio sources and playback options](https://docs.htmlcsstoimage.com/parameters/audio/).

Creation returns an ID, a status URL, and a `RecordingUrl`. Use the `RecordingUrl` like an image URL: embed it in a `<video>` tag, link to it, or download it. If the recording isn't finished when the URL is requested, the request waits and then returns it, so you don't need to check status first.

Checking status is optional, for workflows that track progress or failures. `FetchRecordingStatusAsync` fetches the current state once; HTTP 200 and 202 both return status information. `Ready`, `Failed`, and `Cancelled` are terminal states. A nonterminal state can include an error from a previous attempt. A status this client version doesn't recognize is returned as `RecordingStatus.Unknown`.

Delete recordings individually or in a batch:

```csharp
using var deleted = await client.DeleteRecordingAsync("recording-id");
using var batchDeleted = await client.DeleteRecordingBatchAsync(["first-id", "second-id"]);
```

Both delete methods return `ApiResult<bool?>` with a response of `true` when the API accepts deletion. `DeleteRecordingBatchAsync` (like `DeleteImageBatchAsync`) returns a successful result without sending a request when given no IDs. All recording methods accept a `CancellationToken`.

### Create a batch of recordings

Record two pages with the same viewport and duration. Set each variation’s duration to zero to inherit the shared duration. Each gets its own recording ID and media URL in request order. [Batch recording API reference](https://docs.htmlcsstoimage.com/getting-started/using-the-api/#batch-recording-creation)

```csharp
using var batch = await client.CreateRecordingBatchAsync(
    new CreateUrlRecordingRequest { Url = "https://example.com/", DurationMs = 3000, ViewportWidth = 1280, ViewportHeight = 720 },
    [
        new() { Url = "https://example.com/", DurationMs = 0 },
        new() { Url = "https://example.com/about", DurationMs = 0 }
    ]);
if (batch.Success)
{
    foreach (var recording in batch.Response!)
        Console.WriteLine(recording.RecordingUrl);
}
```

See the [recording guide](https://docs.htmlcsstoimage.com/getting-started/recordings/), [actions reference](https://docs.htmlcsstoimage.com/parameters/actions/), and [trigger reference](https://docs.htmlcsstoimage.com/parameters/trigger/) for examples and available options.

## Creating Images
You can generate images using your HCTI client with strongly typed parameters:

| Type                                                                        | Description                                        |
|-----------------------------------------------------------------------------|----------------------------------------------------|
| [`CreateHtmlCssImageRequest`](Models/Requests/CreateHtmlCssImageRequest.cs) | The request object for creating an image from HTML & CSS content |
| [`CreateUrlImageRequest`](Models/Requests/CreateUrlImageRequest.cs)           | The request object for creating an image from a URL|
| [`CreateTemplatedImageRequest`](Models/Requests/CreateTemplatedImageRequest.cs) | The request object for creating an image from a template |

Here's a basic example of creating an image from HTML & CSS content:
```csharp

var html_request = new CreateHtmlCssImageRequest()
{
    Html = "<h1>Hello World</h1>",
    Css = "h1 { color: red; }",
    ViewportWidth = 200,
    ViewportHeight = 400
};

using var html_image = await client.CreateImageAsync(html_request);

if(html_image.Success)
{
    Console.WriteLine(html_image.Response.Url);
}else{
    Console.WriteLine(html_image.ErrorDetails.Message);
}
```

For URL screenshots, `Headers` sends custom headers with the top-level page request:

```csharp
var urlRequest = new CreateUrlImageRequest
{
    Url = "https://example.com/private-report",
    Headers = new Dictionary<string, string>
    {
        ["Authorization"] = "Bearer short-lived-token",
        ["X-Preview-Mode"] = "enabled"
    },
    AdditionalHeaderOrigins = ["https://api.example.com"],
    IncludeHeadersOnSubrequests = true,
    IdentifyAsHcti = true
};

using var urlImage = await client.CreateImageAsync(urlRequest);
```

Custom headers are restricted to the requested URL's origin. Set `IncludeHeadersOnSubrequests` when same-origin resources also require them, and use `AdditionalHeaderOrigins` to allow an exact cross-origin scheme, host, and port. The [custom headers documentation](https://docs.htmlcsstoimage.com/parameters/headers/) covers request security and the create-and-render format. Avoid putting secrets in signed image URLs.

### Blocking Browser Requests

Use `RequestOverrides` on an HTML/CSS, URL, or template creation request to block matching resources while the page renders. Rules require a URL pattern, at least one resource type, or both:

```csharp
var request = new CreateUrlImageRequest
{
    Url = "https://example.com",
    RequestOverrides =
    [
        new RequestOverride
        {
            Action = RequestOverrideAction.Block,
            Url = "*://cdn.example.com/*.js",
            ResourceTypes = [RequestOverrideResourceType.Script]
        }
    ]
};

using var image = await client.CreateImageAsync(request);
```

The enum values serialize to API strings such as `"block"`, `"script"`, and `"image_set"`. These rules can also be placed in batch default options. Signed create-and-render URLs do not support `RequestOverrides`. See the [request overrides documentation](https://docs.htmlcsstoimage.com/parameters/request_overrides/) for matching behavior and limits.

## Deleting Images

Delete one or more existing images from HCTI and clear them from the CDN using their image IDs:

```csharp
using var result = await client.DeleteImageAsync("your-image-id");

if (!result.Success)
{
    Console.WriteLine(result.ErrorDetails.Message);
}

using var batchResult = await client.DeleteImageBatchAsync(
    ["first-image-id", "second-image-id"]);
```

### Template Helpers
When creating a templated image, you can use static helper methods `FromObject<T>` on the `CreateTemplatedImageRequest` class to generate a template, providing serialization options for AOT/serialization control. See more below in the [Performance & Native AOT](#performance--native-aot) section.
 
```csharp 
// Create a template from an object, using default serialization options. This will warn in AOT scenarios
public static CreateTemplatedImageRequest CreateTemplatedImageRequest.FromObject<T>(T templateValuies, string templateId, long? templateVersion = null)
    
// Create a template from an object, providing JsonSerializationOptions for serialization control
public static CreateTemplatedImageRequest FromObject<T>(T templateValues, string templateId, JsonSerializerOptions jsonSerializerOptions, long? templateVersion = null) 

// Create a template from an object, providing JsonTypeInfo<T>
public static CreateTemplatedImageRequest FromObject<T>(T templateValues, string templateId, JsonTypeInfo<T> typeInfo, long? templateVersion = null) 
```

## Creating an Image Batch

Call `CreateImageBatchAsync<T>` on the client to create a batch of images from a collection of either `CreateHtmlCssImageRequest` or `CreateUrlImageRequest` objects. For templates, use `CreateTemplatedImageBatchAsync` with `TemplatedBatchImageOptions`.

You can construct a `CreateImageBatchRequest` object directly or use the overload on `HtmlCssToImageClient` that accepts `defaultOptions` and `variations` as parameters.


Batch creation responds with an [`ApiResult<CreateImageResponse[]>`](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage/Models/Responses/CreateImageResponse.cs). If your request is successful, the `Response` property will be an array in the order of your `variations`.

## Creating Image URLs

You can generate signed URLs for images without actually calling the API by calling `CreateAndRenderUrl` or one of the `CreateTemplatedImageUrl` methods. 

These methods are synchronous because they don't make any network calls or do heavy IO, and have been designed to be very high performance.

Read more about signed URLs in the [create-and-render docs](https://docs.htmlcsstoimage.com/getting-started/create-and-render/).

These URLs are tied to the API Key & API Id you provide when creating the client. If you change them or disable the keys, you'll need to generate new URLs.

The signature covers the complete query string, including output sizing and cropping options. If you change any query parameter, generate a new signed URL.

These methods are handy when you have a lot of content that may never be rendered, and want to render on-demand, as to not waste your image credits.

### Output Sizing and Cropping

Use `RenderImageOptions` with an existing image, a create-and-render request, or a template URL:

```csharp
var renderOptions = new RenderImageOptions
{
    Format = RenderImageFormat.WEBP,
    Dpi = 144,
    Width = 1200,
    Crop = RenderImageCrop.Rectangle(
        horizontal: RenderImageCropSpan.Sized(
            RenderImageCropSize.Percent(80),
            RenderImageCropOrigin.Center))
};

var existingImageUrl = client.ImageUrl("image-id", renderOptions);

var createAndRenderUrl = client.CreateAndRenderUrl(
    new CreateUrlImageRequest { Url = "https://example.com" },
    renderOptions);

var templatedImageUrl = client.CreateTemplatedImageUrl(
    "template-id",
    new JsonObject { ["title"] = "Hello" },
    templateVersion: null,
    renderOptions);
```

Crop positions and sizes use integer pixels or whole percentages. The [.NET cropping guide](docs/Cropping.md) walks through every crop shape, unit, and origin with complete examples. See the API's [cropping parameters](https://docs.htmlcsstoimage.com/getting-started/using-the-api/#cropping-parameters) for the corresponding raw query parameters.

DPI must be greater than 30 and less than 600; width and height must be greater than zero. If your template model has keys that overlap with render options, the client automatically uses a fallback that the API understands.

## Performance & Native AOT

This library is built with performance in mind and is fully compatible with **Native AOT** (Ahead-of-Time) compilation in .NET 9+. 

The client internally uses source-generated JSON serialization, so no extra configuration is required for standard API requests.

### AOT with Templated Images

When using templates, you provide a custom object for `templateValues`. In a Native AOT environment, reflection is restricted, so you must ensure your types are source-generated. Ensure you use the overloads with `JsonTypeInfo<T>` or `JsonSerializerOptions` to provide serialization options. If you're providing `JsonSerializerOptions`, ensure it has the type info in its resolver chain. Check out the [Microsoft JSON docs](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/source-generation) for more details.

## Other Packages

### HtmlCssToImage.DependencyInjection
Use [HtmlCssToImage.DependencyInjection](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage.DependencyInjection/README.md) to integrate the HtmlCssToImage client into your ASP.NET Core application.

### HtmlCssToImage.Blazor
Use [HtmlCssToImage.Blazor](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage.Blazor/README.md) to generate Open Graph image tags using HCTI links in your Blazor applications.

### HtmlCssToImage.TagHelpers
Use [HtmlCssToImage.TagHelpers](https://github.com/htmlcsstoimage/dotnet-client/blob/main/src/HtmlCssToImage.TagHelpers/README.md) to generate Open Graph image tags in ASP.NET Core Razor Pages and MVC applications.

---

> [!IMPORTANT]
> Check out the [HTML/CSS To Image Docs](https://docs.htmlcsstoimage.com) for more details on the API's features and operations.

> [!TIP]
> Get started for free at [htmlcsstoimage.com](https://htmlcsstoimage.com).

## Templated image batches

Create images from one or more templates with shared defaults and ordered variations:

```csharp
using System.Text.Json.Nodes;
using HtmlCssToImage.Models;
using HtmlCssToImage.Models.Requests;

using var result = await client.CreateTemplatedImageBatchAsync(new CreateTemplatedImageBatchRequest
{
    DefaultOptions = new() { TemplateId = "t-card", TemplateVersion = 3, Format = RenderImageFormat.WEBP },
    Variations =
    [
        new() { TemplateValues = new JsonObject { ["title"] = "First" } },
        new() { TemplateId = "t-other", TemplateValues = new JsonObject { ["title"] = "Second" } }
    ]
});
```

Omitted fields inherit defaults. Supplying a template ID resets the inherited version; omit its version to use latest. Template value objects merge recursively on the API; arrays, scalars, and explicit null values replace defaults. Results preserve input order and identical images reuse existing assets. Each merged values object must be nonempty and satisfy its template's required variables.

See the [API reference](https://docs.htmlcsstoimage.com/getting-started/using-the-api/#batch-templated-image-creation) for plan limits and examples.
