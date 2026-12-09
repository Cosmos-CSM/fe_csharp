using CSharp_Extension.Errors.Abstractions.Bases;
using CSharp_Extension.Errors.Models;

namespace CSharp_Extension.Errors;


/// <summary>
///     Represents exception triggering events for <see cref="ReflectionError"/>.
/// </summary>
public enum ReflectionErrorEvents {

    /// <summary>
    ///     When a type instance couldn't be activated/created via reflection (e.g. <see cref="Activator.CreateInstance(Type)"/> returned null or failed).
    /// </summary>
    INSTANCE_ACTIVATION_FAILED,

    /// <summary>
    ///     When a requested property wasn't found on the target type.
    /// </summary>
    PROPERTY_NOT_FOUND,

    /// <summary>
    ///     When a requested method wasn't found on the target type.
    /// </summary>
    METHOD_NOT_FOUND,

    /// <summary>
    ///     When a requested field wasn't found on the target type.
    /// </summary>
    FIELD_NOT_FOUND,

    /// <summary>
    ///     When a property or field value couldn't be read from the target instance.
    /// </summary>
    VALUE_GET_FAILED,

    /// <summary>
    ///     When a property or field value couldn't be assigned on the target instance.
    /// </summary>
    VALUE_SET_FAILED,

    /// <summary>
    ///     When a type couldn't be resolved/loaded (e.g. via <see cref="Type.GetType(string)"/>).
    /// </summary>
    TYPE_NOT_FOUND,

    /// <summary>
    ///     When an invoked member's declared type doesn't match the expected type.
    /// </summary>
    TYPE_MISMATCH,

    /// <summary>
    ///     Generic framework-level reflection failure not covered by the other specific events.
    /// </summary>
    FRAMEWORK,

    /// <summary>
    ///     Generic reflection failure not covered by the other specific events, potentially due to user code or external factors.
    /// </summary>
    REFLECTION,
}

/// <summary>
///     Represents a reflection-related exception integrated with the CSM framework's basic exception management system.
/// </summary>
public class ReflectionError
    : ErrorBase<ReflectionErrorEvents> {

    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    /// <param name="event">
    ///     exception trigger event.
    /// </param>
    /// <param name="message">
    ///     Exception description message.
    /// </param>
    /// <param name="reflectionException">
    ///     Framework native exception caught.
    /// </param>
    /// <param name="feedback">
    ///     User feedback data.
    /// </param>
    /// <param name="data">
    ///     Internal debugging exception data.
    /// </param>
    public ReflectionError(string message, Exception? reflectionException = null, ErrorFeedback[]? feedback = null, IDictionary<string, object?>? data = null, ReflectionErrorEvents @event = ReflectionErrorEvents.REFLECTION)
        : base(message, @event, reflectionException, feedback ?? [], data ?? new Dictionary<string, object?>()) {
    }
}
