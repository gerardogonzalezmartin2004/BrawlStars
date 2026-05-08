using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MySqlConnector;
using UnityEngine;

// este script sirve para cargar el texto de una consulta SQL desde la carpeta  de Queries. Esto permite organizar mejor las consultas y editarlas sin recompilar el código. El método recibe el nombre del fichero (por ejemplo, "main_menu_user.sql") y devuelve su contenido como string. Si el fichero no se encuentra, se muestra un error en la consola y se devuelve un string vacío.

[DisallowMultipleComponent]
public sealed class DatabaseManager : MonoBehaviour
{
    public static DatabaseManager Instance { get; private set; }

    [Header("Configuración de conexión")]
    [SerializeField] private string host = "127.0.0.1";
    [SerializeField] private int port = 3306;
    [SerializeField] private string database = "brawl_stars";
    [SerializeField] private string user = "root";
    [SerializeField] private string password = "";

    private string ConnectionString =>
        "Server=" + host + ";Port=" + port + ";Database=" + database + ";Uid=" + user + ";Pwd=" + password + ";CharSet=utf8mb4;";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public async Task<List<Dictionary<string, object>>> QueryAsync(string sql, Dictionary<string, object> parameters = null)
    {
        var results = new List<Dictionary<string, object>>();
        try
        {
            await using var connection = new MySqlConnection(ConnectionString);
             await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);
            AddParameters(command, parameters);

            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                results.Add(row);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("[DB] Error en consulta:\n" + ex.Message + "\n\nSQL:\n" + sql);
        }
        return results;
    }

    public async Task<Dictionary<string, object>> QuerySingleAsync(string sql, Dictionary<string, object> parameters = null)
    {
        var rows = await QueryAsync(sql, parameters);
        return rows.Count > 0 ? rows[0] : null;
    }

    public string LoadQuery(string fileName)
    {
        var path = Path.Combine(Application.streamingAssetsPath, "Queries", fileName);
        if (!File.Exists(path))
        {
            Debug.LogError("[DB] Fichero de consulta no encontrado: " + path);
            return string.Empty;
        }
        return File.ReadAllText(path);
    }

    private static void AddParameters(MySqlCommand command, Dictionary<string, object> parameters)
    {
        if (parameters == null)
        {
            return;
        }
        foreach (var kvp in parameters)
        {
            command.Parameters.AddWithValue(kvp.Key, kvp.Value ?? DBNull.Value);
        }
    }
}