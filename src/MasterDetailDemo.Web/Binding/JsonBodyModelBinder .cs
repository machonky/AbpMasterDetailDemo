using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System;

namespace MasterDetailDemo.Web.Binding;

public class JsonBodyModelBinder : IModelBinder
{
    public async Task BindModelAsync(ModelBindingContext bindingContext)
    {
        if (bindingContext == null)
        {
            throw new ArgumentNullException(nameof(bindingContext));
        }

        var contentType = bindingContext.HttpContext.Request.ContentType;
        if (!contentType.Contains("application/json"))
        {
            bindingContext.Result = ModelBindingResult.Failed();
            return;
        }

        using (var reader = new StreamReader(bindingContext.HttpContext.Request.Body))
        {
            var body = await reader.ReadToEndAsync();
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true, // Ignore case when matching JSON properties to C# properties
                    //IgnoreNullValues = true            // Ignore null values in JSON output
                };
                var model = JsonSerializer.Deserialize(body, bindingContext.ModelType, options);
                bindingContext.Result = ModelBindingResult.Success(model);
            }
            catch (JsonException)
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Invalid JSON.");
                bindingContext.Result = ModelBindingResult.Failed();
            }
        }
    }
}
