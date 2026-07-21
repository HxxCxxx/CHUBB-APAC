using System.Text.Json;
using System.Text.Json.Serialization;
using CHUBBbackend.Domain;

namespace CHUBBbackend.Api.Contracts.Converters;

public class LineOfBusinessJsonConverter : JsonConverter<Policy.LineOfBusinessChoices>
{
    public override Policy.LineOfBusinessChoices Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? value = reader.GetString();

        return Policy.TryParseLineOfBusiness(value, out var lineOfBusiness)
            ? lineOfBusiness
            : throw new JsonException($"Invalid line of business: {value}");
    }

    public override void Write(Utf8JsonWriter writer, Policy.LineOfBusinessChoices value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(Policy.LineOfBusinessName(value));
    }
}
