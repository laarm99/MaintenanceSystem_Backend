using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MaintenanceSystem.Infrastructure.Configurations.Common
{
    /// <summary>
    /// Stores an enum as readable text using an explicit map (e.g. Done -> "Realizado"),
    /// so code names and database values can differ.
    /// </summary>
    public class TextEnumConverter<TEnum> : ValueConverter<TEnum, string> where TEnum : struct, Enum
    {
        public TextEnumConverter(IReadOnlyDictionary<TEnum, string> map)
            : base(value => ToText(map, value), text => FromText(map, text))
        {
        }

        private static string ToText(IReadOnlyDictionary<TEnum, string> map, TEnum value)
        {
            return map[value];
        }

        private static TEnum FromText(IReadOnlyDictionary<TEnum, string> map, string text)
        {
            return map.First(x => x.Value == text).Key;
        }
    }
}
