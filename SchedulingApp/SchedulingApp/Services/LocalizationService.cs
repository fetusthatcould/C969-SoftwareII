using System;
using System.Collections.Generic;
using System.Globalization;

namespace SchedulingApp.Services
{
    public static class LocalizationService
    {
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>
        {
            { "FormTitle", "Scheduling App - Login" },
            { "Header", "User Login" },
            { "Username", "Username:" },
            { "Password", "Password:" },
            { "LoginButton", "Log In" },
            { "ExitButton", "Exit" },
            { "LocationPrefix", "Location: " },
            { "EmptyFieldsError", "Please enter both a username and password." },
            { "InvalidCredentialsError", "The username and password do not match." },
            { "DatabaseError", "Unable to connect to the database. Please try again." }
        };

        private static readonly Dictionary<string, string> Spanish = new Dictionary<string, string>
        {
            { "FormTitle", "Aplicación de Citas - Iniciar Sesión" },
            { "Header", "Inicio de Sesión" },
            { "Username", "Usuario:" },
            { "Password", "Contraseña:" },
            { "LoginButton", "Iniciar Sesión" },
            { "ExitButton", "Salir" },
            { "LocationPrefix", "Ubicación: " },
            { "EmptyFieldsError", "Por favor, ingrese un nombre de usuario y una contraseña." },
            { "InvalidCredentialsError", "El nombre de usuario y la contraseña no coinciden." },
            { "DatabaseError", "No se pudo conectar a la base de datos. Inténtelo de nuevo." }
        };

        public static bool IsSpanish()
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                .Equals("es", StringComparison.OrdinalIgnoreCase);
        }

        public static string GetText(string key)
        {
            var dict = IsSpanish() ? Spanish : English;
            return dict.ContainsKey(key) ? dict[key] : key;
        }

        public static string GetUserLocationDisplay()
        {
            RegionInfo region = RegionInfo.CurrentRegion;
            TimeZoneInfo tz = TimeZoneInfo.Local;
            string zoneName = tz.IsDaylightSavingTime(DateTime.Now)
                ? tz.DaylightName
                : tz.StandardName;

            return $"{region.EnglishName} ({zoneName})";
        }
    }
}