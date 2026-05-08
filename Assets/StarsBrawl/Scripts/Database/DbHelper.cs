using System;
using System.Collections.Generic;

// este script sirve para proveer métodos auxiliares para extraer datos de las filas devueltas por las consultas a la base de datos. Cada método recibe un diccionario que representa una fila (con nombres de columnas como claves) y una clave, y devuelve el valor correspondiente convertido al tipo deseado (string, int, long, float o double). Si la clave no existe o el valor es null o no se puede convertir, se devuelve un valor de fallback (por defecto "-" para string y 0 para los tipos numéricos).
public static class DbHelper
{
    public static string GetString(Dictionary<string, object> row, string key, string fallback = "-")
    {
        if (row == null || !row.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        return val.ToString();
    }

    public static int GetInt(Dictionary<string, object> row, string key, int fallback = 0)
    {
        if (row == null || !row.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            return Convert.ToInt32(val);
        }
        catch
        {
            return fallback;
        }
    }

    public static long GetLong(Dictionary<string, object> row, string key, long fallback = 0)
    {
        if (row == null || !row.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            return Convert.ToInt64(val);
        }
        catch
        {
            return fallback;
        }
    }

    public static float GetFloat(Dictionary<string, object> row, string key, float fallback = 0f)
    {
        if (row == null || !row.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            return Convert.ToSingle(val);
        }
        catch
        {
            return fallback;
        }
    }

    public static double GetDouble(Dictionary<string, object> row, string key, double fallback = 0.0)
    {
        if (row == null || !row.TryGetValue(key, out var val) || val == null)
        {
            return fallback;
        }
        try
        {
            return Convert.ToDouble(val);
        }
        catch
        {
            return fallback;
        }
    }
}