using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Infrastructures.Mongo.Options;

namespace WalletPlatform.Shared.Infrastructures.Mongo.Configuration;

/// <summary>
/// Разрешает имя коллекции
/// </summary>
internal sealed class MongoCollectionNameResolver : IMongoCollectionNameResolver
{
    private readonly MongoOptions _options;

    public MongoCollectionNameResolver(IOptions<MongoOptions> options)
    {
        _options = options.Value;
    }

    public string Resolve<TDocument>()
    {
        var type = typeof(TDocument);

        var attr = type.GetCustomAttributes(typeof(MongoCollectionNameAttribute), false)
            .Cast<MongoCollectionNameAttribute>()
            .FirstOrDefault();

        if (attr is not null)
        {
            return attr.CollectionName;
        }

        if (_options.Collections.TryGetValue(type.FullName ?? string.Empty, out var byFullName) &&
            !string.IsNullOrWhiteSpace(byFullName))
        {
            return byFullName.Trim();
        }

        if (_options.Collections.TryGetValue(type.Name, out var byTypeName) &&
            !string.IsNullOrWhiteSpace(byTypeName))
        {
            return byTypeName.Trim();
        }

        return ToSnakeCasePlural(type.Name);
    }

    private static string ToSnakeCasePlural(string source)
    {
        if (string.IsNullOrEmpty(source))
        {
            return "documents";
        }

        Span<char> buffer = stackalloc char[source.Length * 2];
        int j = 0;

        for (int i = 0; i < source.Length; i++)
        {
            char c = source[i];
            if (char.IsUpper(c))
            {
                if (i > 0)
                {
                    buffer[j++] = '_';
                }

                buffer[j++] = char.ToLowerInvariant(c);
            }
            else
            {
                buffer[j++] = c;
            }
        }

        var baseName = new string(buffer[..j]);
        return baseName.EndsWith('s') ? baseName : baseName + "s";
    }
}
