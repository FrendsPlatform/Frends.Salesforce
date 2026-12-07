using System.ComponentModel;

namespace Frends.Salesforce.PubSubPublish.Definitions;

/// <summary>
/// Additional parameters.
/// </summary>
public class Options
{
    /// <summary>
    /// Whether fields missing from the payload are populated automatically with the schema default value,
    /// or null when the field is nullable. When false, publishing fails if any schema field is missing from the payload.
    /// Note that populated values are published and may overwrite existing data in Salesforce.
    /// </summary>
    /// <example>false</example>
    [DefaultValue(false)]
    public bool AutoPopulateMissingFields { get; set; } = false;

    /// <summary>
    /// Whether to throw an error on failure.
    /// </summary>
    /// <example>true</example>
    [DefaultValue(true)]
    public bool ThrowErrorOnFailure { get; set; } = true;

    /// <summary>
    /// Overrides the error message on failure.
    /// </summary>
    /// <example>Custom error message</example>
    [DefaultValue("")]
    public string ErrorMessageOnFailure { get; set; } = string.Empty;
}
