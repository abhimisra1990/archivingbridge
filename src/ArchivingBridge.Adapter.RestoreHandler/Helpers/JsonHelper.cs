using System.Text.Json;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.RestoreHandler.Helpers
{
  public class JsonHelper
  {
    /// <summary>
    /// Gets the json value.
    /// </summary>
    /// <param name="startElement">The start element.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <returns>the json value, if found; otherwise <c>null</c></returns>
    public static JsonElement? GetJsonValue(JsonElement startElement, string propertyName)
    {
      foreach (var curProperty in startElement.EnumerateObject())
      {
        var elementName = curProperty.Name;
        switch (curProperty.Value.ValueKind)
        {
          case JsonValueKind.Array:
          {
            if (elementName == propertyName)
            {
              // Return array is specifically requested.
              return curProperty.Value;
            }

            var jsonArray = curProperty.Value;
            foreach (var item in jsonArray.EnumerateArray())
            {
              GetJsonValue(item, propertyName);
            }

            break;
          }
          default:
          {
            if (elementName == propertyName)
            {
              return curProperty.Value;
            }

            break;
          }
        }
      }

      return null;
    }
  }
}
