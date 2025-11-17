using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;

namespace qa_dotnet_cucumber.Utilities
{
    public static class JsonDataReader
    {
        // Loads JSON data by key and returns a typed object
        public static T LoadData<T>(string filePath, string key)
        {
            var json = File.ReadAllText(filePath);           // Read JSON file content
            var jObject = JObject.Parse(json);               // Parse JSON to JObject
            var dataElement = jObject[key];                 // Get the element by key
            return dataElement.ToObject<T>();               // Convert to typed object
        }
    }
}

