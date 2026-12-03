namespace CapaModelo
{
    public static class Patrones
    {
        public const string Letras = @"^(?=.*[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ])[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s'.-]+$";
        public const string Texto = @"^(?=.*[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ])[^<>]+$";
        public const string SinEtiquetas = @"^[^<>]*$";
        public const string Telefono = @"^[0-9]{8,15}$";
        public const string CI = @"^[0-9]{5,12}( ?- ?[0-9A-Za-z]{1,3})?$";
        public const string NIT = @"^[0-9]{5,20}( ?- ?[0-9A-Za-z]{1,3})?$";
        public const string Usuario = @"^[a-zA-Z0-9._-]{3,50}$";

        public const string MsjLetras = "Solo se permiten letras y espacios.";
        public const string MsjTexto = "Debe contener letras y no puede incluir los caracteres < >.";
        public const string MsjSinEtiquetas = "No puede incluir los caracteres < >.";
        public const string MsjTelefono = "El teléfono solo debe contener números (8 a 15 dígitos).";
        public const string MsjCI = "El CI solo debe contener números (5 a 12), con complemento opcional. Ej: 1234567-1A o 1234567 - 1A";
        public const string MsjNIT = "El NIT debe tener 5 a 20 números, con complemento opcional. Ej: 145454 o 145454 - B";
        public const string MsjUsuario = "El usuario debe tener 3 a 50 caracteres: letras, números, punto, guion o guion bajo, sin espacios.";
    }
}
