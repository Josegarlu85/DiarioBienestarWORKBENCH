using Mi_Diario_de_Bienestar.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Mi_Diario_de_Bienestar.Data
{
    public class DatabaseService
    {
        //Aqui deberemos personalizarlo con la ip, puerto y el nombre de usuario y password
        private readonly string _connectionString =
            "Server=127.0.0.1;Port=3306;Database=app_usuarios;Uid=root;Pwd=1234;";

        // Crea la tabla si no existe
        public async Task InitializeAsync()
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string query = @"
                CREATE TABLE IF NOT EXISTS registro_diario (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    fecha DATE NOT NULL,
                    descripcion VARCHAR(500) NOT NULL,
                    actividad_fisica INT NOT NULL,
                    energia INT NOT NULL
                );";

            using var cmd = new MySqlCommand(query, conn);
            await cmd.ExecuteNonQueryAsync();
        }

        // Obtener todos los registros
        public async Task<List<RegistroDiario>> GetAllAsync()
        {
            var list = new List<RegistroDiario>();

            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string query = @"
                SELECT id, fecha, descripcion, actividad_fisica, energia
                FROM registro_diario
                ORDER BY fecha DESC, id DESC;";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new RegistroDiario
                {
                    Id = reader.GetInt32("id"),
                    Fecha = reader.GetDateTime("fecha"),
                    Descripcion = reader.GetString("descripcion"),
                    ActividadFisica = reader.GetInt32("actividad_fisica"),
                    Energia = reader.GetInt32("energia")
                });
            }

            return list;
        }

        public async Task<RegistroDiario> GetByIdAsync(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();
            string query = @"
                SELECT id, fecha, descripcion, actividad_fisica, energia
                FROM registro_diario
                WHERE id = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new RegistroDiario
                {
                    Id = reader.GetInt32("id"),
                    Fecha = reader.GetDateTime("fecha"),
                    Descripcion = reader.GetString("descripcion"),
                    ActividadFisica = reader.GetInt32("actividad_fisica"),
                    Energia = reader.GetInt32("energia")
                };
            }
            return null;
        }

        // Insertar registro
        public async Task<int> InsertAsync(RegistroDiario r)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string query = @"
                INSERT INTO registro_diario (fecha, descripcion, actividad_fisica, energia)
                VALUES (@fecha, @desc, @actividad, @energia);
                SELECT LAST_INSERT_ID();";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@fecha", r.Fecha);
            cmd.Parameters.AddWithValue("@desc", r.Descripcion);
            cmd.Parameters.AddWithValue("@actividad", r.ActividadFisica);
            cmd.Parameters.AddWithValue("@energia", r.Energia);

            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // Eliminar registro
        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string query = "DELETE FROM registro_diario WHERE id = @id;";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            int rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        // Estadísticas últimos 7 días
        public async Task<(double avgActividad, double avgEnergia)?> GetStatisticsLast7DaysAsync()
        {
            using var conn = new MySqlConnection(_connectionString);
            await conn.OpenAsync();

            string desde = DateTime.Today.AddDays(-6).ToString("yyyy-MM-dd");

            string query = @"
                SELECT AVG(actividad_fisica), AVG(energia)
                FROM registro_diario
                WHERE fecha >= @desde;";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@desde", desde);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync() &&
                !reader.IsDBNull(0) &&
                !reader.IsDBNull(1))
            {
                double act = reader.GetDouble(0);
                double ene = reader.GetDouble(1);
                return (act, ene);
            }

            return null;
        }
    }
}
