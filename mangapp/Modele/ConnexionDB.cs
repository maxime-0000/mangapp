using System;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace mangapp
{
    // Obfuscation simple destinée à éviter une chaîne de connexion lisible directement dans l'assembly.
    // Elle ne protège pas le secret contre une personne qui analyse l'application.
    internal static class ConnexionDB
    {
        private static readonly byte[] Key = new byte[] { 0xA6, 0xC8, 0x49, 0x9E, 0xE3, 0x0D, 0x2C, 0x1B, 0xF4, 0x54, 0x81, 0x29, 0x90, 0xA1, 0x15, 0x00 };
        private static readonly byte[] Payload = new byte[] { 0xF5, 0xAC, 0x39, 0xEB, 0x82, 0x7A, 0x17, 0x2D, 0xC5, 0x6F, 0xA5, 0x13, 0xAA, 0x94, 0x35, 0x3D, 0x84, 0xEC, 0x75, 0xBC, 0xCC, 0x48, 0x55, 0x7E, 0x98, 0x70, 0xA8, 0x01, 0xBC, 0x8A, 0x30, 0x5B, 0xE7, 0x9D, 0x0A, 0xDF, 0xA6, 0x5B, 0x6F, 0x01, 0x91, 0x1C, 0xC5, 0x65, 0xDD, 0xFC, 0x4B, 0x14, 0xC3, 0x8A, 0x1E, 0xDF, 0xEA, 0x5B, 0x72, 0x4D, 0xE1, 0x09, 0xD9, 0x29, 0xFC, 0xFD, 0x58, 0x4C, 0x91, 0xE6, 0x79, 0xB9, 0x9A, 0x18, 0x2A, 0x2F, 0xCF, 0x4A, 0xFB, 0x10, 0xB8, 0xD7 };

        private static string DecodeConnectionString()
        {
            var bytes = new byte[Payload.Length];
            for (var i = 0; i < Payload.Length; i++)
                bytes[i] = (byte)(Payload[i] ^ Key[i % Key.Length] ^ (byte)i);

            return Encoding.UTF8.GetString(bytes);
        }

        public static async Task<MySqlConnection> GetOpenConnectionAsync()
        {
            var connection = new MySqlConnection(DecodeConnectionString());
            try
            {
                await connection.OpenAsync();
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }

        public static MySqlConnection GetOpenConnection()
        {
            var connection = new MySqlConnection(DecodeConnectionString());
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}