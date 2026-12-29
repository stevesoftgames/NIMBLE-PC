using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Nimble.Core;

// Versioned simulation journal. The digest detects accidental corruption only.
public static class JournalFormat
{
    private sealed record Envelope(int Version, byte[] Payload, string Digest);
    private static readonly JsonSerializerOptions Strict = new()
    {
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        MaxDepth = 6
    };

    public static byte[] Encode(Journal journal)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(journal, Strict);
        return JsonSerializer.SerializeToUtf8Bytes(new Envelope(1, data,
            Convert.ToHexString(SHA256.HashData(data))), Strict);
    }

    public static Journal Decode(byte[] bytes)
    {
        if (bytes.Length is 0 or > 8192) throw new InvalidDataException("Invalid journal size.");
        try
        {
            var file = JsonSerializer.Deserialize<Envelope>(bytes, Strict);
            if (file is not { Version: 1, Payload: not null } ||
                file.Digest != Convert.ToHexString(SHA256.HashData(file.Payload)))
                throw new InvalidDataException("Unknown or damaged journal.");
            var journal = JsonSerializer.Deserialize<Journal>(file.Payload, Strict);
            // Require the exact v1 field set, including optional constructor arguments.
            if (journal == null || !file.Payload.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(journal, Strict)))
                throw new InvalidDataException("Incomplete journal.");
            return journal;
        }
        catch (JsonException e) { throw new InvalidDataException("Malformed journal.", e); }
    }
}
