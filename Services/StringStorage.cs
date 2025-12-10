using StringAnalyzerApi.Models;
namespace StringAnalyzerApi.Services
{
    public class StringStorage
    {
        private readonly Dictionary<string, StringRecord> _store = new();
        public bool Exists(string hash) => _store.ContainsKey(hash);
        public void Save(StringRecord record) => _store[record.Id] = record;
        public StringRecord? Get(string valueHash) =>
            _store.ContainsKey(valueHash) ? _store[valueHash] : null;

        public IEnumerable<StringRecord> GetAll() => _store.Values;
        public bool Delete(string valueHash) => _store.Remove(valueHash);
    }
}
