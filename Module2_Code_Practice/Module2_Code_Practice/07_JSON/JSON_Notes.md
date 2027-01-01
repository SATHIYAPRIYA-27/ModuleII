# JSON serialization

- JSON is a text format commonly used to exchange data between frontend and backend applications.
- Serialization converts a C# object into JSON.
- Deserialization converts JSON into a C# object.
- `System.Text.Json` provides `JsonSerializer`.
- `JsonSerializer.Serialize(object)` creates JSON text.
- `JsonSerializer.Deserialize<T>(json)` creates an object of type `T` from JSON.
