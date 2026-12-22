using System.Text.Json.Serialization;

namespace FreeLicenseCleaner;

// ASF disables reflection-based JSON serialization in its trimmed runtime.
[JsonSourceGenerationOptions(WriteIndented = true, GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(CleanerState))]
internal sealed partial class CleanerJsonContext : JsonSerializerContext { }
