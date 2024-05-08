using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;

namespace MasterDetailDemo.Web.Binding;

public class JsonBodyModelBinderProvider<T> : IModelBinderProvider
{
    public IModelBinder GetBinder(ModelBinderProviderContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        if (context.Metadata.ModelType == typeof(T))
        {
            return new JsonBodyModelBinder();
        }

        return null;
    }
}