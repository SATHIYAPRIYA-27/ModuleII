# Asynchronous programming notes

- `Task` represents an asynchronous operation with no result value.
- `Task<T>` represents an asynchronous operation that returns a value of type `T`.
- Use async APIs for I/O-bound work such as HTTP, database, file, and network operations.
- `async` does not automatically create a new thread.
- Prefer `await` rather than blocking with `.Result` or `.Wait()`.
- Avoid unobserved fire-and-forget tasks. For reliable background work, use a managed background service and handle exceptions.
