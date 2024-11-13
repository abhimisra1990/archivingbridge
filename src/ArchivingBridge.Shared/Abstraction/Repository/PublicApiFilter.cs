using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository
{
  public class PublicApiFilter: ISchemaFilter, IDocumentFilter
  {
    private readonly Type _publicApiAttribute = typeof(PublicApiAttribute);

    private static HashSet<string> _publicSchemaKeys = new HashSet<string>();

    /// <inheritdoc />
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
      _publicSchemaKeys.Add(typeof(ProblemDetails).FullName);
      if (context.Type.GetCustomAttribute(_publicApiAttribute) != null)
      {
        _publicSchemaKeys.Add(context.Type.FullName);
      }
    }

    /// <inheritdoc />
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
      FilterSchemas(swaggerDoc);
      FilterPaths(swaggerDoc, context);
    }
    private static void FilterSchemas(OpenApiDocument swaggerDoc)
    {
      foreach (var key in swaggerDoc.Components.Schemas.Keys)
      {
        if (_publicSchemaKeys.Any(x => x.EndsWith(key)))
        {
          continue;
        }
        swaggerDoc.Components.Schemas.Remove(key);
      }
    }

    private void FilterPaths(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
      foreach (var apiDescription in context.ApiDescriptions)
      {
        var actionDescriptor = (ControllerActionDescriptor)apiDescription.ActionDescriptor;
        if (actionDescriptor.ControllerTypeInfo.GetCustomAttributes(_publicApiAttribute, true).Any() ||
            actionDescriptor.MethodInfo.GetCustomAttributes(_publicApiAttribute, true).Any())
        {
          continue;
        }
        var route = "/" + apiDescription.RelativePath?.TrimEnd('/');
        swaggerDoc.Paths.Remove(route);
      }
    }
  }
}
