using System.Globalization;
using System.Text;

namespace selaskar.Abstractions.Core.Extensions;

public static class CompositeFormatExtensions
{
    /// <exception cref="FormatException"/>
    /// <exception cref="ArgumentNullException"/>
    public static string FormatMessage(this CompositeFormat format, params object?[] parameters) =>
        string.Format(CultureInfo.InvariantCulture, format, parameters);
}
