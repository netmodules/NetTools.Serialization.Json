# NetTools.Serialization.Json Documentation

**NetTools.Serialization.Json** is a lightweight, extensible .NET Standard 2.1 library for JSON serialization, deserialization, formatting, validation, and dynamic JSON traversal. Developed and maintained by [NetModules Ltd](https://github.com/netmodules).

For JSON Schema validation, see the companion package [NetTools.Serialization.JsonSchema](https://github.com/netmodules/NetTools.Serialization.JsonSchema).

---

## Table of Contents

1. [Installation & Namespaces](#installation--namespaces)
2. [Quick Start](#quick-start)
3. [Serialization](#serialization)
   - [Basic Object Serialization](#basic-object-serialization)
   - [Empty/Null Fields and Private Members](#emptynull-fields-and-private-members)
   - [Supported Primitive and Special Types](#supported-primitive-and-special-types)
4. [Deserialization](#deserialization)
   - [Strongly Typed Deserialization](#strongly-typed-deserialization)
   - [Runtime Type and Instance Overloads](#runtime-type-and-instance-overloads)
   - [Types Without a Parameterless Constructor](#types-without-a-parameterless-constructor)
   - [Deserializing Primitive Wrapper Types](#deserializing-primitive-wrapper-types)
   - [Flexible Enum Parsing](#flexible-enum-parsing)
   - [Handling Truncated or Broken JSON](#handling-truncated-or-broken-json)
5. [Global Configuration Options](#global-configuration-options)
   - [Duplicate Dictionary Keys](#duplicate-dictionary-keys)
   - [Excluding Members Programmatically](#excluding-members-programmatically)
6. [Attributes](#attributes)
   - [JsonName](#jsonname)
   - [JsonIgnore](#jsonignore)
   - [JsonPath](#jsonpath)
   - [KnownObject](#knownobject)
   - [JsonSerializer](#jsonserializer)
7. [Deserializing Interfaces and Abstract Types](#deserializing-interfaces-and-abstract-types)
8. [Custom Serializers (IStringSerializer)](#custom-serializers-istringserializer)
   - [Built-In Serializers](#built-in-serializers)
   - [Creating and Registering a Custom Serializer](#creating-and-registering-a-custom-serializer)
   - [Per-Member and Per-Type Serializers](#per-member-and-per-type-serializers)
9. [Working with DynamicJson](#working-with-dynamicjson)
10. [Dictionaries, Lists, and Recursive Query Extensions](#dictionaries-lists-and-recursive-query-extensions)
    - [Converting Between Objects, JSON, Dictionaries, and Lists](#converting-between-objects-json-dictionaries-and-lists)
    - [Recursive Lookups on Enumerables](#recursive-lookups-on-enumerables)
    - [Dictionary and List Extension Helpers](#dictionary-and-list-extension-helpers)
11. [Formatting, Validation, and String Utilities](#formatting-validation-and-string-utilities)
    - [BeautifyJson](#beautifyjson)
    - [MinifyJson and Comment Stripping](#minifyjson-and-comment-stripping)
    - [IsValidJson](#isvalidjson)
    - [String Helper Extensions](#string-helper-extensions)
12. [API Reference Summary](#api-reference-summary)
13. [License and Support](#license-and-support)

---

## Installation & Namespaces

Install via the .NET CLI:

```bash
dotnet add package NetTools.Serialization.Json
```

Or via the NuGet Package Manager Console:

```powershell
Install-Package NetTools.Serialization.Json
```

### Target Framework & Dependencies

- **Target Framework:** `.NET Standard 2.1`
- **Dependencies:** `System.Text.Json` (used for UTF-8 JSON validation in `IsValidJson`)

### Namespaces

| Namespace | Contents |
| --- | --- |
| `NetTools.Serialization` | `Json`, `IStringSerializer`, `JsonProperty`, `Extensions`, `DictionaryExtensions`, `ListExtensions`, `StringExtensions` |
| `NetTools.Serialization.Attributes` | `JsonName`, `JsonIgnore`, `JsonPath`, `KnownObject`, `JsonSerializer` |
| `NetTools.Serialization.Objects` | `DynamicJson` |
| `NetTools.Serialization.Serializers` | `StringSerializerFactory` and built-in `IStringSerializer` implementations |

---

## Quick Start

```csharp
using System;
using NetTools.Serialization;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public bool IsDeveloper { get; set; }
}

var person = new Person
{
    Name = "John",
    Age = 30,
    IsDeveloper = true
};

// Serialize to JSON (camelCase by default)
string json = person.ToJson();
// Output: {"name":"John","age":30,"isDeveloper":true}

// Deserialize back to a strongly typed object
Person restored = Json.FromJson<Person>(json);

// Or inspect dynamically without defining a class
dynamic dyn = json.ToDynamic();
Console.WriteLine($"{dyn.name} ({dyn.age})");
```

---

## Serialization

### Basic Object Serialization

Use the `ToJson<T>` extension method (or call `Json.ToJson(...)` statically) to convert any .NET object, collection, dictionary, anonymous type, or primitive into a JSON string.

```csharp
using NetTools.Serialization;

var payload = new
{
    Id = 42,
    Title = "Hello World",
    Tags = new[] { "dotnet", "json" }
};

string json = payload.ToJson();
// {"id":42,"title":"Hello World","tags":["dotnet","json"]}
```

### Empty/Null Fields and Private Members

`ToJson<T>` accepts two optional boolean parameters:

```csharp
public static string ToJson<T>(
    this T @this,
    bool serializeEmptyFields = false,
    bool includePrivates = false)
```

- **`serializeEmptyFields`** (default `false`): When `false`, properties and fields with `null` values are omitted from the JSON output. When `true`, `null` members are explicitly written as `"memberName":null`.
- **`includePrivates`** (default `false`): When `false`, only public readable properties and non-private readable fields are serialized. When `true`, private and internal properties/fields are also serialized (unless ignored via `[JsonIgnore]`, `[NonSerialized]`, or `Json.AddNonSerializedMember`).

```csharp
public class Account
{
    public string Username { get; set; }
    public string Bio { get; set; }
    private string InternalCode { get; set; } = "SEC-01";
}

var account = new Account { Username = "jdoe", Bio = null };

// Omits null Bio and private InternalCode
string minimal = account.ToJson();
// {"username":"jdoe"}

// Includes null Bio and private InternalCode
string full = account.ToJson(serializeEmptyFields: true, includePrivates: true);
// {"username":"jdoe","bio":null,"internalCode":"SEC-01"}
```

### Supported Primitive and Special Types

- **Strings:** Standard JSON escape sequences (`\"`, `\\`, `\b`, `\f`, `\t`, `\n`, `\r`, `\0`, `\/`) are automatically escaped. Characters with code points above `159` are encoded as `\uXXXX`.
- **Numbers:** `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float`, `double`, `decimal`, `IntPtr`, and `UIntPtr`. `float.NaN`, `float.Infinity`, `double.NaN`, and `double.Infinity` are serialized as `null`.
- **Booleans:** Serialized as `true` or `false`.
- **Enums:** Serialized as quoted strings. When `Json.AutoCamelCase` is `true`, the first character of the enum name is lowercased.
- **Lists and Arrays:** Any `IList` implementation is serialized as a JSON array `[...]`.
- **Dictionaries:** Generic `Dictionary<TKey, TValue>`, subclasses of `Dictionary<,>`, and `IDictionary` implementations are serialized as JSON objects `{...}`. Keys are supported when the key type is `string`, has a registered `IStringSerializer`, or (when `Json.AutoCastKeys` is `true`) is an `Enum` or implements `IConvertible`.
- **Exceptions and Assemblies:** Types assignable to `Exception` or `Assembly` are serialized as quoted strings using `.ToString()`.
- **Built-In Complex Types:** `DateTime`, `TimeSpan`, `Guid`, `Uri`, `IPAddress`, `byte[]`, and `DynamicJson` are handled by built-in `IStringSerializer` classes.

---

## Deserialization

### Strongly Typed Deserialization

Use `Json.FromJson<T>` to deserialize a JSON string into a new instance of `T`:

```csharp
using NetTools.Serialization;

string json = "{\"name\":\"Jane\",\"age\":28,\"isDeveloper\":true}";
Person person = Json.FromJson<Person>(json);
```

To populate private/internal setters or fields during deserialization, pass `includePrivates: true`:

```csharp
Person person = Json.FromJson<Person>(json, includePrivates: true);
```

### Runtime Type and Instance Overloads

When the target type is only known at runtime, use `TypeFromJson`, `ObjectFromJson`, or the instance `FromJson<T>` extension:

```csharp
// From a System.Type
Type targetType = typeof(Person);
object result = targetType.TypeFromJson(json, includePrivates: false);

// From an existing object instance (creates a new populated instance of its runtime type)
object template = new Person();
object result2 = template.ObjectFromJson(json);

// Typed instance extension (requires non-null instance)
Person result3 = new Person().FromJson(json);
```

> **Note:** `ObjectFromJson` and `TypeFromJson` throw `NullReferenceException` if called on a `null` reference. Prefer `Json.FromJson<T>(jsonString)` whenever `T` is known at compile time.

### Types Without a Parameterless Constructor

If a target class does not define a public parameterless constructor, `NetTools.Serialization.Json` automatically allocates an uninitialized instance via `FormatterServices.GetUninitializedObject` and populates its writable members directly. Pass `includePrivates: true` if the properties have `private set` accessors.

```csharp
public class ImmutableToken
{
    public string Value { get; private set; }
    public int Level { get; private set; }

    public ImmutableToken(string value, int level)
    {
        Value = value;
        Level = level;
    }
}

string json = "{\"value\":\"abc\",\"level\":3}";
var token = Json.FromJson<ImmutableToken>(json, includePrivates: true);
```

### Deserializing Primitive Wrapper Types

When a JSON value is a primitive (a quoted string or number) and the target .NET type is a custom class or struct without a custom serializer, the reader inspects:

1. Public constructors accepting a single primitive parameter (or where any remaining parameters are optional).
2. Public static `implicit` or `explicit` conversion operators (`op_Implicit` / `op_Explicit`) accepting a single primitive parameter.

This enables strongly typed value-wrapper classes (such as custom ID or name wrappers) to deserialize seamlessly from JSON strings or numbers without extra boilerplate.

### Flexible Enum Parsing

Enum deserialization is case-insensitive. If a direct `Enum.Parse` fails, the parser retries after removing spaces and periods, and then after removing hyphens and underscores (for example, `"United States"` or `"united-states"` will match `UnitedStates`). If no value matches, `0` is returned.

### Handling Truncated or Broken JSON

When `Json.ParseBroken` is `true` (the default), the reader makes a best-effort attempt to parse incomplete or truncated JSON objects and arrays up to the point of truncation (for instance, partially downloaded network payloads). If a dictionary or object has an odd trailing token without a matching value, the incomplete trailing key is discarded and the remaining parsed pairs are returned.

Set `Json.ParseBroken = false` to enforce complete closing brackets (`}` / `]`) and paired key/value counts.

---

## Global Configuration Options

All global settings are static fields on `NetTools.Serialization.Json`:

| Field | Type | Default | Description |
| --- | --- | --- | --- |
| `Json.AutoCamelCase` | `bool` | `true` | Converts the first letter of serialized property/field names and enum names to lowercase. Overridden per member by `[JsonName]`. |
| `Json.ForceCamelCaseStringKeys` | `bool` | `false` | When `true` alongside `AutoCamelCase`, forces dictionary string keys (and stringified keys) to camelCase during serialization. |
| `Json.IgnoreCase` | `bool` | `true` | Matches JSON keys to .NET properties and fields case-insensitively during deserialization. |
| `Json.ParseBroken` | `bool` | `true` | Enables best-effort parsing of truncated/incomplete JSON objects and arrays. |
| `Json.AutoCastKeys` | `bool` | `true` | Automatically converts dictionary keys that are `Enum` or implement `IConvertible` (such as `int` or `bool`) to and from JSON strings. |
| `Json.DuplicateDictionaryKeysMode` | `Json.DuplicateDictionaryKeys` | `KeepAll` | Controls how duplicate keys in a JSON object are handled when deserializing into a dictionary. |
| `Json.SerializationFactory` | `StringSerializerFactory` | Built-in serializers | Singleton registry used to add custom `IStringSerializer` implementations. |

### Duplicate Dictionary Keys

`Json.DuplicateDictionaryKeysMode` supports three modes defined in `Json.DuplicateDictionaryKeys`:

| Mode | Behavior |
| --- | --- |
| `DuplicateDictionaryKeys.KeepAll` | Keeps the first key as-is and appends an incrementing number to subsequent duplicates (e.g., `"id"`, `"id2"`, `"id3"`). Default mode. |
| `DuplicateDictionaryKeys.KeepFirst` | Keeps the first value encountered for a key and ignores later duplicate keys. |
| `DuplicateDictionaryKeys.KeepLast` | Overwrites earlier values so the last occurrence of a duplicate key wins. |

```csharp
Json.DuplicateDictionaryKeysMode = Json.DuplicateDictionaryKeys.KeepLast;
var data = "{\"id\":1,\"id\":2}".ToDictionary();
// data["id"] == 2
```

### Excluding Members Programmatically

When you cannot modify a class to add `[JsonIgnore]`, exclude specific properties or fields using `Json.AddNonSerializedMember`:

```csharp
Json.AddNonSerializedMember(typeof(ThirdPartyModel), "InternalSecret");
```

> **Important:** Member metadata is cached per type on first use. Register non-serialized members during application startup before the first serialization or deserialization of that type. Exclusions also apply to derived types.

---

## Attributes

All attributes live in `NetTools.Serialization.Attributes`.

### JsonName

Maps a property or field to an explicit JSON key name during both serialization and deserialization. Overrides `Json.AutoCamelCase`.

```csharp
using NetTools.Serialization.Attributes;

public class UserProfile
{
    [JsonName("user_id")]
    public int UserId { get; set; }

    [JsonName("display-name")]
    public string DisplayName { get; set; }
}
```

### JsonIgnore

Excludes a property or field from serialization and deserialization under all configurations, even when `includePrivates: true`.

```csharp
using NetTools.Serialization.Attributes;

public class Session
{
    public string Token { get; set; }

    [JsonIgnore]
    public string PasswordHash { get; set; }
}
```

> **Compatibility:** `NetTools.Serialization.Json` also respects `[System.Text.Json.Serialization.JsonIgnore]` and `[System.NonSerialized]` on properties and fields.

### JsonPath

Flattens nested JSON objects or array elements into top-level properties or fields during deserialization. Supports dot notation for nested objects and square-bracket indexing for arrays.

```csharp
using System;
using NetTools.Serialization.Attributes;

public class PostSummary
{
    public int Id { get; set; }

    [JsonPath("title.rendered")]
    public string Title { get; set; }

    [JsonPath("items[0].createdAt")]
    public DateTime FirstItemDate { get; set; }
}
```

Given:

```json
{
  "id": 101,
  "title": { "rendered": "Release Notes" },
  "items": [
    { "createdAt": "2026-01-15T09:30:00Z" }
  ]
}
```

Deserializing into `PostSummary` populates `Id`, `Title`, and `FirstItemDate` directly.

### KnownObject

Specifies the concrete type to instantiate when deserializing an interface, abstract type, base class, or collection interface. Can be placed on classes, interfaces, properties, or fields (`AllowMultiple = true`).

```csharp
using System.Collections.Generic;
using NetTools.Serialization.Attributes;

[KnownObject(typeof(Customer))]
public interface ICustomer
{
    string Name { get; set; }
}

public class Customer : ICustomer
{
    public string Name { get; set; }
}

public class Order
{
    [KnownObject(typeof(List<string>))]
    public ICollection<string> LineItems { get; set; }
}
```

> **Compatibility:** `System.Runtime.Serialization.KnownTypeAttribute` is also supported as a fallback at the type level and on `IStringSerializer` implementations.

### JsonSerializer

Attaches a custom `IStringSerializer` directly to a class, interface, property, or field without registering it globally in `Json.SerializationFactory`. The specified serializer type must implement `IStringSerializer` and provide a parameterless constructor.

```csharp
using NetTools.Serialization.Attributes;

public class EventRecord
{
    [JsonSerializer(typeof(CustomUnixDateSerializer))]
    public DateTime Timestamp { get; set; }
}
```

---

## Deserializing Interfaces and Abstract Types

Normally, deserializing into an interface or abstract class fails because the runtime cannot instantiate an interface directly. `NetTools.Serialization.Json` solves this in three ways:

1. **Type-level `[KnownObject]` (or `[KnownType]`):** Decorate the interface or base class with `[KnownObject(typeof(ConcreteType))]`.
2. **Member-level `[KnownObject]`:** Decorate a property or field typed as an interface (such as `ICollection<string>`) with `[KnownObject(typeof(List<string>))]`.
3. **Custom `IStringSerializer`:** When you do not own the interface source code, create an `IStringSerializer` decorated with `[KnownObject(typeof(IExternalInterface))]` and register it via `Json.SerializationFactory.AddSerializer(...)`.

```csharp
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

string json = "{\"name\":\"Alice\",\"age\":34}";
IPerson person = Json.FromJson<IPerson>(json);
```

---

## Custom Serializers (IStringSerializer)

### Built-In Serializers

`Json.SerializationFactory` automatically discovers and registers all built-in `IStringSerializer` implementations in `NetTools.Serialization.Serializers` on startup:

| Serializer Class | Target Type | Serialized Format | Deserialization Notes |
| --- | --- | --- | --- |
| `DateTimeSerializer` | `System.DateTime` | UTC ISO 8601 (`"yyyy-MM-ddTHH:mm:ss.fffZ"`) | Parses via `DateTime.Parse` |
| `TimeSpanSerializer` | `System.TimeSpan` | ISO 8601 duration via `XmlConvert.ToString` (e.g., `"PT1H30M"`) | Supports ISO 8601 durations (starting with `P`/`p`) and standard `TimeSpan.Parse` formats |
| `GuidSerializer` | `System.Guid` | Quoted GUID string | Parses via `Guid.Parse` |
| `UriSerializer` | `System.Uri` | Quoted URI string | Parses with `UriKind.RelativeOrAbsolute` |
| `IpAddressSerializer` | `System.Net.IPAddress` | Quoted IP address string | Parses via `IPAddress.Parse` |
| `ByteArraySerializer` | `byte[]` | JSON numeric array (e.g., `[1,2,3]`) | Parses comma-separated byte elements |
| `DynamicJsonSerializer` | `DynamicJson` | JSON object or array string | Constructs a `DynamicJson` instance |

You can override any built-in serializer by registering your own `IStringSerializer` for the same type via `Json.SerializationFactory.AddSerializer(...)`.

### Creating and Registering a Custom Serializer

Implement `NetTools.Serialization.IStringSerializer` and decorate your class with one or more `[KnownObject(typeof(...))]` attributes:

```csharp
using System;
using NetTools.Serialization;
using NetTools.Serialization.Attributes;

[KnownObject(typeof(Version))]
public class VersionSerializer : IStringSerializer
{
    public object FromString(string obj, Type t)
    {
        return Version.TryParse(obj, out var version) ? version : null;
    }

    public string ToString(object obj)
    {
        if (obj is Version version)
        {
            // Wrap JSON string outputs in double quotes
            return version.ToString().AddDoubleQuotes();
        }

        return null;
    }
}

// Register globally once at startup
Json.SerializationFactory.AddSerializer(new VersionSerializer());
```

Key rules when writing an `IStringSerializer`:

- **`ToString(object obj)`:** Return the exact JSON token. For JSON strings, wrap the return value with `.AddDoubleQuotes()`. For JSON numbers, booleans, arrays, or objects, omit outer quotes. Return `null` or `""` to fall back to the default writer.
- **`FromString(string obj, Type t)`:** Receives the JSON token with outer double quotes already stripped. Return the deserialized object, or return `null` to fall back to the default reader.
- **Type Registration:** Classes registered via `Json.SerializationFactory.AddSerializer` must have at least one `[KnownObject(typeof(...))]` or `[KnownType(typeof(...))]` attribute; otherwise `InvalidOperationException` is thrown.

### Per-Member and Per-Type Serializers

To apply a custom serializer only to a specific property, field, class, or interface without registering it globally, use `[JsonSerializer(typeof(MySerializer))]`:

```csharp
public class PackageInfo
{
    [JsonSerializer(typeof(VersionSerializer))]
    public Version Version { get; set; }
}
```

---

## Working with DynamicJson

`NetTools.Serialization.Objects.DynamicJson` inherits from `DynamicObject` and lets you inspect, modify, and re-serialize arbitrary JSON objects and arrays without defining model classes.

```csharp
using System;
using System.Collections.Generic;
using NetTools.Serialization;
using NetTools.Serialization.Objects;

string json = "{\"user\":{\"name\":\"Sam\",\"roles\":[\"admin\",\"editor\"]}}";

// Create via extension method or constructor
dynamic doc = json.ToDynamic();
// Or: DynamicJson doc = new DynamicJson(json);

// Dynamic property access (falls back to lowercase lookup automatically)
Console.WriteLine(doc.user.name);       // Sam
Console.WriteLine(doc.User.Name);       // Sam (lowercase fallback)
Console.WriteLine(doc.user.roles[0]);   // admin

// Indexer access
Console.WriteLine(doc["user"]["name"]); // Sam

// Mutate or add new properties dynamically
doc.user.active = true;
doc.meta = new Dictionary<string, object> { { "version", 2 } };

// Check root JSON shape
bool isObj = doc.IsObject; // true
bool isArr = doc.IsArray;  // false

// Serialize back to JSON
string updatedJson = doc.ToString();
```

### DynamicJson Conversions

`DynamicJson` provides convenient conversion operators:

- `string json = (string)dynamicJson;` (explicit cast to JSON string, equivalent to `.ToString()`)
- `Dictionary<string, object> dict = dynamicJson;` (implicit conversion when `IsObject` is `true`)
- `List<object> list = dynamicJson;` (implicit conversion when `IsArray` is `true`)

Nested dictionaries and lists assigned to or loaded into `DynamicJson` are automatically wrapped in `DynamicJson`.

---

## Dictionaries, Lists, and Recursive Query Extensions

### Converting Between Objects, JSON, Dictionaries, and Lists

`NetTools.Serialization.Json` provides conversion helpers between objects, JSON strings, `Dictionary<string, object>`, and `List<object>`:

```csharp
using System.Collections.Generic;
using NetTools.Serialization;

// JSON object string -> Dictionary<string, object>
Dictionary<string, object> dict = "{\"name\":\"Alex\",\"score\":99}".ToDictionary();

// .NET object -> Dictionary<string, object>
Dictionary<string, object> objDict = person.ToDictionary(includePrivates: false);

// Dictionary<string, object> -> strongly typed object
Person restored = Json.FromDictionary<Person>(objDict);

// Dictionary<string, object> -> JSON string
string dictJson = Json.FromDictionary<string>(objDict);

// Dictionary<string, object> -> runtime Type
object typed = typeof(Person).TypeFromDictionary(objDict);

// JSON array string -> List<object>
List<object> items = "[{\"id\":1},{\"id\":2}]".ToList();
```

### Recursive Lookups on Enumerables

`NetTools.Serialization.Extensions` provides safe recursive lookup and type-conversion helpers across nested dictionaries, lists, and `IEnumerable` graphs:

```csharp
using System.Collections.Generic;
using NetTools.Serialization;

var data = "{\"users\":[{\"name\":\"Maya\",\"timeout\":\"PT30S\"}]}".ToDictionary();

// Safe lookup with TryGetValueRecursive (supports mixed string keys and int list indices)
if (data.TryGetValueRecursive<string>(out var name, "users", 0, "name"))
{
    Console.WriteLine(name); // Maya
}

// Case-insensitive lookup with default fallback
string fallback = data.GetValueRecursive(ignoreCase: true, @default: "Unknown", "USERS", 0, "NAME");

// Automatic TimeSpan conversion (ISO 8601 and standard formats)
TimeSpan timeout = data.GetValueRecursive<TimeSpan>("users", 0, "timeout");

// Single-level lookups
bool found = data.TryGetValueAs<List<object>>(out var users, "users");
```

Available methods on `Extensions`:

- `GetValueAs<T>(key)` / `GetValueAs<T>(ignoreCase, key)` / `GetValueAs<T>(@default, key)` / `GetValueAs<T>(ignoreCase, @default, key)`
- `TryGetValueAs<T>(out T value, key)` / `TryGetValueAs<T>(ignoreCase, out T value, key)`
- `GetValueRecursive<T>(params object[] keys)` / `GetValueRecursive<T>(ignoreCase, params object[] keys)`
- `GetValueRecursive<O, T>(@default, params object[] keys)` / `GetValueRecursive<O, T>(ignoreCase, @default, params object[] keys)`
- `TryGetValueRecursive<T>(out T value, params object[] keys)` / `TryGetValueRecursive<T>(ignoreCase, out T value, params object[] keys)`

### Dictionary and List Extension Helpers

For simpler strongly typed lookups on `Dictionary<string, object>` and `List<object>`:

```csharp
// DictionaryExtensions
int score = dict.GetDictionaryValue(0, "score");
string city = dict.GetDictionaryValueRecursive("Unknown", "address", "city");

// ListExtensions
string first = list.GetListValue("none", 0);
int nested = list.GetListValueRecursive(-1, 0, 2);
```

---

## Formatting, Validation, and String Utilities

### BeautifyJson

Formats a JSON string with 2-space indentation and newlines for readability:

```csharp
string compact = "{\"name\":\"John\",\"tags\":[\"a\",\"b\"]}";
string pretty = compact.BeautifyJson();
```

### MinifyJson and Comment Stripping

`MinifyJson` removes unnecessary whitespace outside of string literals and strips comments in all three common styles:

- Single-line slash comments: `// comment`
- Single-line hash comments: `# comment`
- Multi-line block comments: `/* comment */`

```csharp
string jsonWithComments = @"{
  // User name
  ""name"": ""John"",
  /* Multi-line
     comment */
  # Hash comment
  ""active"": true
}";

string minified = jsonWithComments.MinifyJson();
// {"name":"John","active":true}
```

### IsValidJson

`StringExtensions.IsValidJson` validates a JSON string using `System.Text.Json.Utf8JsonReader` and outputs a diagnostic message if invalid:

```csharp
public static bool IsValidJson(
    this string s,
    out string invalid,
    bool allowComments = true,
    bool allowTrailingCommas = true,
    bool allowUnescapedNewlines = true)
```

Example:

```csharp
using NetTools.Serialization;

if (!rawJson.IsValidJson(out string error))
{
    Console.WriteLine($"Invalid JSON: {error}");
}

// Strict RFC-style validation
bool strictValid = rawJson.IsValidJson(
    out string strictError,
    allowComments: false,
    allowTrailingCommas: false,
    allowUnescapedNewlines: false);
```

### String Helper Extensions

| Method | Description |
| --- | --- |
| `s.AddDoubleQuotes()` | Wraps `s` in leading and trailing double quotes (`"value"`). Returns `""` if null or empty. |
| `s.RemoveDoubleQuotes()` | Removes a single leading and/or trailing double quote from `s`. |
| `s.DecodeUnicodeCharacters()` | Unescapes URI-escaped sequences via `Uri.UnescapeDataString`. |

---

## API Reference Summary

### `NetTools.Serialization.Json`

- **Fields:** `AutoCamelCase`, `ForceCamelCaseStringKeys`, `IgnoreCase`, `ParseBroken`, `AutoCastKeys`, `DuplicateDictionaryKeysMode`, `SerializationFactory`
- **Member Exclusion:** `AddNonSerializedMember(Type, string)`
- **Serialize:** `ToJson<T>(this T, bool serializeEmptyFields = false, bool includePrivates = false)`
- **Deserialize:** `FromJson<T>(string, bool = false)`, `FromJson<T>(this T, string, bool = false)`, `ObjectFromJson(this object, string, bool = false)`, `TypeFromJson(this Type, string, bool = false)`
- **Dictionary / List / Dynamic:** `ToDictionary<T>`, `FromDictionary<T>`, `FromDictionary`, `ObjectFromDictionary`, `TypeFromDictionary`, `ToList`, `ToDynamic<T>`
- **Formatting & Strings:** `BeautifyJson`, `MinifyJson`, `AddDoubleQuotes`, `RemoveDoubleQuotes`, `DecodeUnicodeCharacters`

### `NetTools.Serialization.Attributes`

- `JsonName(string name)`
- `JsonIgnore()`
- `JsonPath(string path)`
- `KnownObject(Type type)`
- `JsonSerializer(Type serializer)`

### `NetTools.Serialization.Objects`

- `DynamicJson` (`IsObject`, `IsArray`, `_dictionary`, `_list`, indexers, dynamic member/index binding, `ToString()`, string/dictionary/list cast operators)

### `NetTools.Serialization.Serializers`

- `StringSerializerFactory` (`AddSerializer(IStringSerializer)`)
- `ByteArraySerializer`, `DateTimeSerializer`, `DynamicJsonSerializer`, `GuidSerializer`, `IpAddressSerializer`, `TimeSpanSerializer`, `UriSerializer`

---

## License and Support

`NetTools.Serialization.Json` is released under the [MIT License](https://tldrlegal.com/license/mit-license).

- **Organization:** [NetModules Ltd](https://github.com/netmodules)
- **Repository:** [https://github.com/netmodules/NetTools.Serialization.Json](https://github.com/netmodules/NetTools.Serialization.Json)
- **Issues & Discussions:** [GitHub Issues](https://github.com/netmodules/NetTools.Serialization.Json/issues)
- **Companion Library:** [NetTools.Serialization.JsonSchema](https://github.com/netmodules/NetTools.Serialization.JsonSchema)
