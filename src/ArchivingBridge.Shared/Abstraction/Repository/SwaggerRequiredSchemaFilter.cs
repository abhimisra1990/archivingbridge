using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository
{
  /// <summary>
  /// Implementation of <see cref="ISchemaFilter" /> to mark properties with <see cref="SwaggerRequiredAttribute" /> as required in the swagger documentation.
  /// </summary>
  public class SwaggerRequiredSchemaFilter: ISchemaFilter
  {
    private readonly Type _swaggerRequiredAttribute = typeof(SwaggerRequiredAttribute);

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
      PropertyInfo[] properties = context.Type.GetProperties();

      foreach (PropertyInfo property in properties)
      {
        var attribute = property.GetCustomAttribute(_swaggerRequiredAttribute);

        if (attribute == null)
        {
          continue;
        }

        var propertyNameInCamelCasing = char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1);

        if (schema.Required == null)
        {
          schema.Required = new HashSet<string>
        {
          propertyNameInCamelCasing
        };
        }
        else
        {
          schema.Required.Add(propertyNameInCamelCasing);
        }
      }

      // set nullable to false for required properties
      if (schema.Properties == null)
      {
        return;
      }

      var requiredButNullableProperties = schema.Properties
        .Where(x => x.Value.Nullable && schema.Required.Contains(x.Key))
        .ToList();

      foreach (var property in requiredButNullableProperties)
      {
        property.Value.Nullable = false;
      }
    }
  }
}
