namespace TravelingApp.Application._Shared.Helpers
{
    public static class SortFields
    {
        /// <summary>Separa los campos de orden, delimitados por comas o puntos y comas.</summary>
        public static string[] Split(string? orderBy)
        {
            return orderBy?.Split([',', ';'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries) ?? [];
        }
    }
}
