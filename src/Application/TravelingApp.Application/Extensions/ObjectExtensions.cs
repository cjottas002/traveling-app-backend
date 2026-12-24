using System.Globalization;

namespace TravelingApp.Application.Extensions
{
    public static class ObjectExtensions
    {
        /// <summary>
        /// Convierte un valor de enumeración a su valor entero correspondiente.
        /// </summary>
        /// <param name="enunValue">El valor de la enumeración a convertir.</param>
        /// <returns>El valor entero correspondiente al valor de la enumeración.</returns>
        public static int ToInt(this Enum enunValue)
        {
            return Convert.ToInt32(enunValue);
        }

        /// <param name="value">El objeto a convertir.</param>
        extension(object value)
        {
            /// <summary>
            /// Convierte un objeto a un entero.
            /// </summary>
            /// <returns>El valor entero resultante.</returns>
            public long ToLong()
            {
                return long.Parse(value.ToString()!);
            }

            /// <summary>
            /// Convierte un objeto a un valor decimal.
            /// </summary>
            /// <returns>El valor decimal resultante.</returns>
            public decimal ToDecimal()
            {
                return decimal.Parse(value.ToString()!, CultureInfo.InvariantCulture);
            }

            /// <summary>
            /// Convierte un objeto a un valor double.
            /// </summary>
            /// <returns>El valor double resultante.</returns>
            public double ToDouble()
            {
                return double.Parse(value.ToString()!, CultureInfo.InvariantCulture);
            }

            /// <summary>
            /// Intenta convertir un objeto a un valor decimal.
            /// </summary>
            /// <returns>True si la conversión fue exitosa; de lo contrario, false.</returns>
            public bool TryParseDecimal()
            {
                return decimal.TryParse(value.ToString(), CultureInfo.InvariantCulture, out _);
            }

            /// <summary>
            /// Convierte un objeto a un GUID.
            /// </summary>
            /// <returns>El GUID resultante.</returns>
            public Guid ToGuid()
            {
                return Guid.Parse(value.ToString()!);
            }

            /// <summary>
            /// Intenta convertir un objeto a un valor entero.
            /// </summary>
            /// <returns>True si la conversión fue exitosa; de lo contrario, false.</returns>
            public bool TryParseInt()
            {
                return int.TryParse(value.ToString(), out _);
            }

            /// <summary>
            /// Convierte un objeto a un entero.
            /// </summary>
            /// <returns>El valor entero resultante.</returns>
            public int ToInt()
            {
                return int.Parse(value.ToString()!);
            }
        }

        /// <summary>
        /// Valida que el argumento de un constructor no sea nulo.
        /// </summary>
        /// <typeparam name="T">El tipo del argumento a validar.</typeparam>
        /// <param name="constructorArgument">El argumento a validar.</param>
        /// <returns>El argumento si no es nulo.</returns>
        /// <exception cref="ArgumentNullException">Lanza una excepción si el argumento es nulo.</exception>
        public static T ValidateArgument<T>(this T constructorArgument)
        {
            return constructorArgument ?? throw new ArgumentNullException(typeof(T).Name);
        }

        extension(string value)
        {
            /// <summary>
            /// Convierte una cadena de fecha en formato 'dd/MM/yyyy' a 'yyyyMMdd'.
            /// </summary>
            public string ToCompactDate()
            {
                return DateTime.TryParseExact(value.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) 
                    ? date.ToString("yyyyMMdd", CultureInfo.InvariantCulture) 
                    : string.Empty;
            }

            /// <summary>
            /// Convierte una hora en formato 'HH:mm:ss' o similar a 'HHmmss'.
            /// </summary>
            public string ToCompactTime()
            {
                return TimeSpan.TryParse(value.Trim(), CultureInfo.InvariantCulture, out var time) 
                    ? time.ToString("hhmmss") 
                    : string.Empty;
            }
        }
    }
}
