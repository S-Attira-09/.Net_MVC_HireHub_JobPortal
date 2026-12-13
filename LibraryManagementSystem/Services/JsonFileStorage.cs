using System.Text.Json;

namespace LibraryManagementSystem.Services
{
    /// <summary>Saves and loads all library data to a JSON file.</summary>
    public class JsonFileStorage : IStorage
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
        private readonly string _filePath;

        public JsonFileStorage(string filePath) => _filePath = filePath;

        public bool Exists => File.Exists(_filePath);

        public LibraryData Load()
        {
            if (!File.Exists(_filePath)) return new LibraryData();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<LibraryData>(json, Options) ?? new LibraryData();
            }
            catch (JsonException)
            {
                // Corrupted file: start fresh instead of crashing
                return new LibraryData();
            }
        }

        public void Save(LibraryData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(data, Options));
        }
    }
}
