![NetTools.Serialization.Json](https://raw.githubusercontent.com/netmodules/NetTools.Serialization.Json/master/assets/banner.png)

# NetTools.Serialization.Json

[![NuGet](https://img.shields.io/nuget/v/NetTools.Serialization.Json.svg)](https://www.nuget.org/packages/NetTools.Serialization.Json/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://tldrlegal.com/license/mit-license)
[![.NET Standard 2.1](https://img.shields.io/badge/.NET%20Standard-2.1-512BD4.svg)](https://dotnet.microsoft.com/)
[![NetModules Ltd](https://img.shields.io/badge/Organization-NetModules%20Ltd-0EA5E9.svg)](https://github.com/netmodules)

**NetTools.Serialization.Json** is a lightweight yet powerful .NET Standard 2.1 class library designed for JSON serialization, deserialization, formatting, validation, and dynamic traversal. It offers an intuitive API for working with JSON in .NET applications without heavy external dependencies.

**For JSON Schema Validation**, check out [NetTools.Serialization.JsonSchema](https://github.com/netmodules/NetTools.Serialization.JsonSchema).

Evolving from the "Really simple JSON parser in ~300 lines", NetTools.Serialization.Json has grown into an extensible solution built around factory and injection patterns. It seamlessly supports complex scenarios such as deserializing into interface types, flattening nested JSON paths, parsing incomplete JSON payloads, and plugging in custom serializers.

## Features

- **Minimal & Focused:** Lightweight `.NET Standard 2.1` design with clean extension methods and zero bloat.
- **Interface & Polymorphic Deserialization:** Deserialize directly into interfaces and abstract types using `[KnownObject]`, `[KnownType]`, or custom `IStringSerializer` implementations.
- **Extensible Serialization Pipeline:** Built-in serializers for `DateTime`, `TimeSpan`, `Guid`, `Uri`, `IPAddress`, `byte[]`, and `DynamicJson`, plus global (`Json.SerializationFactory`) or per-member (`[JsonSerializer]`) custom serializer injection.
- **Flexible Configuration:** Toggle camelCasing, case-insensitive matching, private member inclusion, null-field output, broken/truncated JSON recovery, and duplicate dictionary key handling.
- **Rich Attributes:** Customize names with `[JsonName]`, exclude members with `[JsonIgnore]`, and map nested values directly to top-level properties with `[JsonPath]`.
- **Dynamic & Collection Helpers:** Convert JSON or objects to `DynamicJson`, `Dictionary<string, object>`, or `List<object>`, and query nested graphs safely with recursive lookup extensions.
- **Formatting & Validation:** Prettify JSON with `BeautifyJson()`, strip whitespace and comments (`//`, `/* */`, `#`) with `MinifyJson()`, and validate JSON strings with `IsValidJson()`.

## Getting Started

### Installation

Install via the .NET CLI:

```bash
dotnet add package NetTools.Serialization.Json
```

Or via the NuGet Package Manager Console:

```powershell
Install-Package NetTools.Serialization.Json
```

### Quick Examples

#### Serialize an Object to JSON

```csharp
using System;
using NetTools.Serialization;

var person = new
{
    Name = "John",
    Age = 30,
    IsDeveloper = true
};

string jsonString = person.ToJson();
Console.WriteLine(jsonString);
// Output: {"name":"John","age":30,"isDeveloper":true}
```

#### Deserialize JSON to a Strongly Typed Object

```csharp
using System;
using NetTools.Serialization;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsDeveloper { get; set; }
}

string jsonString = "{\"name\":\"John\",\"age\":30,\"isDeveloper\":true}";
Person person = Json.FromJson<Person>(jsonString);
Console.WriteLine($"Name: {person.Name}, Age: {person.Age}, Developer: {person.IsDeveloper}");
```

#### Work with Dynamic JSON

```csharp
using System;
using NetTools.Serialization;

string jsonString = "{\"name\":\"John\",\"age\":30,\"isDeveloper\":true}";
dynamic person = jsonString.ToDynamic();
Console.WriteLine($"Name: {person.name}, Age: {person.age}, Developer: {person.isDeveloper}");
```

#### Beautify, Minify, and Validate JSON

```csharp
using System;
using NetTools.Serialization;

string uglyJson = "{\"name\":\"John\",\"age\":30,\"isDeveloper\":true}";
string prettyJson = uglyJson.BeautifyJson();
Console.WriteLine(prettyJson);

string minifiedJson = prettyJson.MinifyJson();
Console.WriteLine(minifiedJson);

if (minifiedJson.IsValidJson(out string error))
{
    Console.WriteLine("Valid JSON!");
}
else
{
    Console.WriteLine($"Invalid JSON: {error}");
}
```

### Deserializing to Interfaces

NetTools.Serialization.Json simplifies deserializing into interface types. Use the `[KnownObject]` attribute or register a custom `IStringSerializer` via `Json.SerializationFactory` when you do not own the source code for the interface.

```csharp
using System;
using NetTools.Serialization;
using NetTools.Serialization.Attributes;

[KnownObject(typeof(Person))]
public interface IPerson
{
    string Name { get; set; }
    int Age { get; set; }
}

public class Person : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
}

string jsonString = "{\"name\":\"John\",\"age\":30}";
IPerson person = Json.FromJson<IPerson>(jsonString);
Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
```

## Documentation

For complete API documentation, configuration options, attributes, custom serializers, `DynamicJson` usage, and recursive collection helpers, see the [Full Documentation](DOCUMENTATION.md).

## Contributing

We welcome contributions! To get involved:

1. Fork [NetTools.Serialization.Json](https://github.com/netmodules/NetTools.Serialization.Json), make improvements, and submit a pull request.
2. Code will be reviewed upon submission.
3. Join discussions via the [issues board](https://github.com/netmodules/NetTools.Serialization.Json/issues).

## License

NetTools.Serialization.Json is licensed under the [MIT License](https://tldrlegal.com/license/mit-license), allowing unrestricted use, modification, and distribution. If you use NetTools.Serialization.Json in your own project, we would love to hear about your experience.

Developed by [NetModules Ltd](https://github.com/netmodules).
