namespace CSharp_Extension.Common;


/// <summary>
///     Stores common use constants.
/// </summary>
public struct Constants {

    /// <summary>
    ///     Stores constants related with servers environment unstored by them.
    /// </summary>
    public struct Server {

        /// <summary>
        ///     Content type used by default on HTTP requests and responses.
        /// </summary>
        public const string DEF_CONTENT_TYPE = "application/json";

        /// <summary>
        ///     Full content type definition used by default on HTTP requests and responses.
        /// </summary>
        public const string DEF_FULL_CONTENT_TYPE = "application/json; charset=utf-8";

        /// <summary>
        ///     Key used to identify the name of the local host server.
        /// </summary>
        public const string LOCALHOST = "localhost";

        /// <summary>
        ///     Key used to identify the tracer value.
        /// </summary>
        public const string TRACER = "Tracer";

        /// <summary>
        ///     Key used to identify the name of the address server.
        /// </summary>
        public const string ADDRESS = "Address";

        /// <summary>
        ///     Key used to identify the server message for request received.
        /// </summary>
        public const string REQUEST_RECEIVED = "Request Received";

        /// <summary>
        ///     Key used to identify the Details field in Estela Object.
        /// </summary>
        public const string DETAILS = "Details";

        /// <summary>
        ///     Key used to identify the Falure field in Estela Object.
        /// </summary>
        public const string FAILURE = "Failure";

        /// <summary>
        ///     Key used to identify the connection value in stored data.
        /// </summary>
        public const string CONNECTION = "Connection";

    }

    /// <summary>
    ///  Stores constants related with CSM Ecosystem unstored by them.
    /// </summary>
    public struct System {

        /// <summary>
        ///     Signature used to identify a CSM project on system environment.
        /// </summary>
        public const string SIGNATURE = "Signature";

    }

    /// <summary>
    ///     Stores constants related with CSM Databases unstored by them.
    /// </summary>
    public struct Database {

        /// <summary>
        ///     Name used to identify the database design factory on system environment.
        /// </summary>
        public const string DESIGN_FACTORY = "DesignFactory";

        /// <summary>
        ///     Name used to identify the database on system environment.
        /// </summary>
        public const string DATABASE = "Database";
    }

    /// <summary>
    ///     Stores constants related with .NET Framework unstored by them.
    /// </summary>
    public struct Framework {

        /// <summary>
        ///     ASPNETCORE environment variable key where the framework stores system environment.
        /// </summary>
        public const string ASPNETCORE_ENVIRONEMNT = "ASPNETCORE_ENVIRONMENT";

        /// <summary>
        ///     DOTNET environment variable key where the framework stores system environment.
        /// </summary>
        public const string DOTNET_ENVIRONMENT = "DOTNET_ENVIRONMENT";

        /// <summary>
        ///     File name key.
        /// </summary>
        public const string FILE = "File";

        /// <summary>
        ///     Key used to identify the name of the application directory.
        /// </summary>
        public const string APPLICATION_DIRECTORY = "Application Directory";

    }

    /// <summary>
    ///     Stores environment variables values identifications on system environment identification.
    /// </summary>
    /// <remarks>
    ///      These are evaluated matching with the value at <see cref="Framework.ASPNETCORE_ENVIRONEMNT"/> env var.
    /// </remarks>
    public struct Environments {

        /// <summary>
        ///     Specifies the value on development environment.
        /// </summary>
        public const string DEVELOPMENT = "development";

        /// <summary>
        ///     Specifies the value on development environment.
        /// </summary>
        public const string DEV = "dev";

        /// <summary>
        ///     Specifies the value on production environment.
        /// </summary>
        public const string PRODUCTION = "production";

        /// <summary>
        ///     Specifies the value on production environment.
        /// </summary>
        public const string PROD = "prod";

        /// <summary>
        ///     Specifies the value on quality environment.
        /// </summary>
        public const string QUALITY = "quality";

        /// <summary>
        ///     Specifies the value on quality environment.
        /// </summary>
        public const string QA = "qa";

        /// <summary>
        ///     Specifies the value on laboratory environment.
        /// </summary>
        public const string LABORATORY = "laboratory";

        /// <summary>
        ///     Specifies the value on laboratory environment.
        /// </summary>
        public const string LAB = "lab";
    }

    /// <summary>
    ///     Stores common constant user messages.
    /// </summary>
    public struct Messages {

        /// <summary>
        ///     Default user advise displayed when an unrecognized exception was caught.
        /// </summary>
        public const string DEFAULT_USER_ADVISE = "Exception unhandled, please contact your services administrator.";

        /// <summary>
        ///     Key used to identify the generic advice title. 
        /// </summary>
        public const string MESSAGE = "Message";

        /// <summary>
        ///     Key used to identify the Stack Trace message on system environment.
        /// </summary>
        public const string STACK_TRACE = "StackTrace";

        /// <summary>
        ///     User advice displayed when a server request was successfully served.
        /// </summary>
        public const string REQUEST_SERVED_SUCCESSFUL_ADVICE = "Request served successful";

        /// <summary>
        ///     User advice displayed when a server request was served with failures.
        /// </summary>
        public const string REQUEST_SERVED_WITH_FAILURE_ADVICE = "Request served with failure";

    }


}
