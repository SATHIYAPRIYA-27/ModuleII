# File handling quick reference

| Method | Purpose |
|---|---|
| `File.Create()` | Creates a file and returns a stream |
| `File.WriteAllText()` | Creates/overwrites and writes text |
| `File.ReadAllText()` | Reads all text |
| `File.AppendAllText()` | Appends text |
| `File.Exists()` | Checks whether a file exists |
| `File.Delete()` | Deletes a file |

`FileStream` reads/writes bytes. `Encoding.UTF8.GetBytes()` converts text to bytes, and `Encoding.UTF8.GetString()` converts bytes back to text.
Use `using` so the stream is disposed automatically.
