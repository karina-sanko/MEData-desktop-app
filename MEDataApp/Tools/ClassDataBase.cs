using System.Data.SQLite;

namespace MEDataApp.Tools
{
    public class ClassDataBase
    {
        private static ClassDataBase instance;
        private static readonly object _lock = new object();
        private static string _connectString;
        private SQLiteConnection connection;

        private ClassDataBase()
        {
            if (string.IsNullOrEmpty(_connectString))
                throw new InvalidOperationException("Не ініціалізоване підключення до бази даних");

            connection = new SQLiteConnection($"Data Source={_connectString};");
            connection.Open();
        }

        public static void Initialize(string connectString)
        {
            if (string.IsNullOrEmpty(_connectString))
                _connectString = connectString;
        }

        public static ClassDataBase GetInstance()
        {
            lock (_lock)
            {
                if (instance == null)
                    instance = new ClassDataBase();
            }
            return instance;
        }

        public int ExecuteNonQuery(string sSql)
        {
            int n = 0;

            using (SQLiteCommand sqlCommand = connection.CreateCommand())
            {
                sqlCommand.CommandText = sSql;
                n = sqlCommand.ExecuteNonQuery();
            }

            return n;
        }

        public List<Dictionary<string, object>> ExecuteListDictionary(string sSql)
        {
            if (string.IsNullOrWhiteSpace(sSql))
                throw new ArgumentException("Переданий SQL-запит - порожній", nameof(sSql));

            var rows = new List<Dictionary<string, object>>();

            using (SQLiteCommand sqlCommand = connection.CreateCommand())
            {
                sqlCommand.CommandText = sSql;
                using (SQLiteDataReader dataReader = sqlCommand.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        rows.Add(ReadRow(dataReader));
                    }
                }
            }
            return rows;
        }

        public List<string> ExecuteSingleColumnList(string sSql)
        {
            if (string.IsNullOrWhiteSpace(sSql))
                throw new ArgumentException("Переданий SQL-запит - порожній", nameof(sSql));

            var result = new List<string>();

            using (SQLiteCommand sqlCommand = connection.CreateCommand())
            {
                sqlCommand.CommandText = sSql;
                using (SQLiteDataReader dataReader = sqlCommand.ExecuteReader())
                {
                    while (dataReader.Read())
                    {
                        if (!dataReader.IsDBNull(0))
                            result.Add(dataReader.GetString(0));
                    }
                }
            }

            return result;
        }

        public Dictionary<string, object> ExecuteDictionary(string sSql)
        {
            if (string.IsNullOrWhiteSpace(sSql))
                throw new ArgumentException("Переданий SQL-запит - порожній", nameof(sSql));

            using (SQLiteCommand sqlCommand = connection.CreateCommand())
            {
                sqlCommand.CommandText = sSql;

                using (SQLiteDataReader dataReader = sqlCommand.ExecuteReader())
                {
                    if (dataReader.Read())
                        return ReadRow(dataReader);
                }
            }
            return new Dictionary<string, object>();
        }

        private Dictionary<string, object> ReadRow(SQLiteDataReader reader)
        {
            var row = new Dictionary<string, object>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                object? value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                row[columnName] = value;
            }

            return row;
        }

        // Повертає один прочитаний рядок, після чого його в коді можна буде перетворити на інший тип
        public string Execute(string sSql)
        {
            if (string.IsNullOrWhiteSpace(sSql))
                throw new ArgumentException("Переданий SQL-запит - порожній", nameof(sSql));

            string result = "";

            using (SQLiteCommand sqlCommand = connection.CreateCommand())
            {
                sqlCommand.CommandText = sSql;

                using (SQLiteDataReader dataReader = sqlCommand.ExecuteReader())
                {
                    if (dataReader.Read())
                    {
                        object value = dataReader.GetValue(0);
                        result = value?.ToString() ?? string.Empty;
                    }
                }
            }
            return result;
        }
    }
}
