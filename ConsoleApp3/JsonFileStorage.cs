using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ConsoleApp3
{
    public class JsonFileStorage<T> : IStorage<T>
    {
        private readonly string _path;
        public JsonFileStorage(string path)
        {
            _path = path;
        }

        public async Task SaveAsync(List<T> items)
        {
            var json = JsonConvert.SerializeObject(items, Newtonsoft.Json.Formatting.Indented);
            await File.WriteAllTextAsync(json, _path);
        }

        public List<T> Load()
        {
            if (!File.Exists(_path))
            {
                return new List<T>();
            }


            var json = File.ReadAllText(_path);
            return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
        }
    }
}
