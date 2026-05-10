using GamanetHomework.Model;
using System.IO;

namespace GamanetHomework.DataSource
{
    internal class CsvPersonDataSource
    {
        private readonly _AppContext _appContext;

        public CsvPersonDataSource(_AppContext context)
        {
            _appContext = context;
        }

        public async Task<List<PersonEntity>> LoadPersonsAsync()
        {
            return await Task.Run(() => LoadPersons()).ConfigureAwait(false);
        }

        public List<PersonEntity> LoadPersons()
        {
            var result = new List<PersonEntity>();
            var csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PersonsDemo.csv");

            if (!File.Exists(csvPath))
                throw new FileNotFoundException($"PersonsDemo.csv not found: {csvPath}");

            var lines = File.ReadAllLines(csvPath);

            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = ParseCsvLine(line);
                if (parts.Length < 6)
                    throw new InvalidDataException($"Invalid CSV line: {line}");

                var record = new CsvPersonRecord
                {
                    Name = parts[0],
                    Country = parts[1],
                    Address = parts[2],
                    PostalZip = parts[3],
                    Email = parts[4],
                    Phone = parts[5]
                };

                var person = new PersonEntity();
                person.CopyFrom(record);
                result.Add(person);
            }

            return result;
        }

        // Handles quoted fields like "P.O. Box 109, 6590 Lorem. St."
        private static string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var current = new System.Text.StringBuilder();
            var inQuotes = false;

            foreach (var ch in line)
            {
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (ch == ',' && !inQuotes)
                {
                    result.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            result.Add(current.ToString().Trim()); // last field
            return result.ToArray();
        }
    }
}