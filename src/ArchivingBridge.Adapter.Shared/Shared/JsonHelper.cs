using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Bosch.Nexeed.ArchivingBridge.Adapter.Shared.Helpers
{
  public class JsonHelper
  {
    private static ILogger? _logger;

    protected JsonHelper(ILogger logger)
    {
      _logger = logger;
    }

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

    /// <summary>
    /// Gets the json properties for a single level.
    /// </summary>
    /// <param name="startElement">The start element.</param>
    /// <returns>the json elements for a single level</returns>
    public static IDictionary<string, JsonProperty> GetJsonPropertiesForSingleLevel(JsonElement startElement)
    {
      var jsonProperties = new Dictionary<string, JsonProperty>();

      foreach (var curProperty in startElement.EnumerateObject())
      {
        jsonProperties.Add(curProperty.Name, curProperty);
      }

      return jsonProperties;
    }

    /// <summary>
    /// Gets the required string value.
    /// </summary>
    /// <param name="startElement">The start element.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <returns>the required string value, if json value is not empty; otherwise empty string</returns>
    /// <exception cref="System.Text.Json.JsonException">
    /// Json element \"{propertyName}\" does not contain a valid identifier string: \"{stringValue}\".
    /// or
    /// Json element \"{propertyName}\" is missing in meta data information.
    /// </exception>
    public static string GetRequiredStringValue(JsonElement startElement, string propertyName)
    {
      string stringValue;
      var stringValueJson = JsonHelper.GetJsonValue(startElement, propertyName);

      if (stringValueJson != null)
      {
        stringValue = stringValueJson.Value.ToString();

        if (String.IsNullOrWhiteSpace(stringValue))
        {
          _logger!.LogError($"Json element \"{propertyName}\" does not contain a valid string: \"{stringValue}\".");
          throw new JsonException(
            $"Json element \"{propertyName}\" does not contain a valid string: \"{stringValue}\".");
        }
      }
      else
      {
        _logger!.LogError($"Json element \"{propertyName}\" is missing in meta data information.");
        throw new JsonException($"Json element \"{propertyName}\" is missing in meta data information.");
      }

      return stringValue;
    }

    /// <summary>
    /// Gets the required date value.
    /// </summary>
    /// <param name="startElement">The start element.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <returns>the required date value, if json value contains proper date string; otherwise empty string</returns>
    /// <exception cref="System.Text.Json.JsonException">
    /// Json element \"{propertyName}\" does not contain a valid date time value string: \"{dateValueJson.Value}\".
    /// or
    /// Json element \"{propertyName}\" is missing in meta data information.
    /// </exception>
    public static DateTime? GetRequiredDateValue(JsonElement startElement, string propertyName)
    {
      DateTime? dateValue = null;
      var dateValueJson = JsonHelper.GetJsonValue(startElement, propertyName);

      if (dateValueJson != null)
      {
        if (DateTime.TryParse(dateValueJson.Value.ToString(), out var reqDate))
        {
          dateValue = reqDate;
        }
        else
        {
          _logger!.LogError($"Json element \"{propertyName}\" does not contain a valid date time value string: \"{dateValueJson.Value}\".");
          throw new JsonException(
            $"Json element \"{propertyName}\" does not contain a valid date time value string: \"{dateValueJson.Value}\".");
        }
      }
      else
      {
        _logger!.LogError($"Json element \"{propertyName}\" is missing in meta data information.");
        throw new JsonException($"Json element \"{propertyName}\" is missing in meta data information.");
      }

      return dateValue;
    }

    /// <summary>
    /// Gets the optional string value.
    /// </summary>
    /// <param name="startElement">The start element.</param>
    /// <param name="propertyName">Name of the property.</param>
    /// <returns>the optional string value or null if json element not found</returns>
    /// <exception cref="System.Text.Json.JsonException">Json element \"{propertyName}\" does not contain a valid string: \"{stringValueJson.Value}\".</exception>
    public static string? GetOptionalStringValue(JsonElement startElement, string propertyName)
    {
      string? stringValue = null;
      var stringValueJson = JsonHelper.GetJsonValue(startElement, propertyName);

      if (stringValueJson != null)
      {
        stringValue = stringValueJson.Value.ToString();

        if (String.IsNullOrWhiteSpace(stringValue))
        {
          _logger!.LogError($"Json element \"{propertyName}\" does not contain a valid string: \"{stringValueJson.Value}\".");
          throw new JsonException($"Json element \"{propertyName}\" does not contain a valid string: \"{stringValueJson.Value}\".");
        }
      }

      return stringValue;
    }
  }
}
