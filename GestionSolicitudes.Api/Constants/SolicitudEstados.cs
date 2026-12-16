namespace GestionSolicitudes.Api.Constants
{
    public static class SolicitudEstados
    {
        public const string Pendiente = "Pendiente";
        public const string EnProceso = "En proceso";
        public const string Finalizada = "Finalizada";

        public const string PatronRegex =
            "^(Pendiente|En proceso|Finalizada)$";

        public static readonly string[] Todos =
        {
            Pendiente,
            EnProceso,
            Finalizada
        };
    }
}
