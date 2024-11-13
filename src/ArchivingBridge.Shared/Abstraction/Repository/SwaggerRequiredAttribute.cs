using System;

namespace Bosch.Nexeed.ArchivingBridge.Abstraction.Repository
{
  /// <summary>
  /// Attribute to determine if a property is required for the OpenAPI spec generation.
  /// </summary>
  [AttributeUsage(AttributeTargets.Property)]
  public class SwaggerRequiredAttribute: Attribute
  {
  }
}
