using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Lab3.Models;
using System.Linq;


namespace Lab3
{
    public class JsonDispatcher
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };


        public async Task<List<Record>> LoadFromFileAsync(string path)
        {
            if (!File.Exists(path))
                return new List<Record>();


            using var stream = File.OpenRead(path);
            var items = await JsonSerializer.DeserializeAsync<List<Record>>(stream, _options);
            return items ?? new List<Record>();
        }


        public async Task SaveToFileAsync(string path, IEnumerable<Record> items)
        {
            using var stream = File.Create(path);
            await JsonSerializer.SerializeAsync(stream, items.ToList(), _options);
        }

        public Stream GetReadOnlyStream(IEnumerable<Record> items)
        {
            var ms = new MemoryStream();
            JsonSerializer.Serialize(ms, items.ToList(), _options);
            ms.Position = 0;
            return ms;
        }

        public List<Record> Deserialize(string json)
        {
            return JsonSerializer.Deserialize<List<Record>>(json, _options) ?? new List<Record>();
        }


        public string Serialize(IEnumerable<Record> items)
        {
            return JsonSerializer.Serialize(items.ToList(), _options);
        }
    }
}