using System.Reflection;

using CSharp_Extension.Common.Utils.Abstractions.Interfaces;
using CSharp_Extension.Errors;

namespace CSharp_Extension.Common.Utils;


/// <inheritdoc cref="IObjectUtils"/>
public class ObjectUtils
    : IObjectUtils {

    /// <inheritdoc/>
    public TObject Clone<TObject>(TObject obj) {
        if (obj is null)
            return obj;

        Type objType = typeof(TObject);

        TObject? Cloned = (TObject?)Activator.CreateInstance(objType)
            ?? throw new ReflectionError(
                    "Failed to activate instance",
                    @event: ReflectionErrorEvents.INSTANCE_ACTIVATION_FAILED,
                    data: new Dictionary<string, object?> {
                        { nameof(objType), objType.FullName  },
                    }
                );

        PropertyInfo[] ObjectPropertiesInfo = objType.GetProperties();
        foreach (PropertyInfo PropertyInfo in ObjectPropertiesInfo) {
            object? OriginalValue = PropertyInfo.GetValue(obj);
            PropertyInfo.SetValue(Cloned, OriginalValue);
        }

        return Cloned.GetHashCode() == obj?.GetHashCode()
            ? throw new SystemError("Duplicated instance hashcodes found")
            : Cloned;
    }
}
