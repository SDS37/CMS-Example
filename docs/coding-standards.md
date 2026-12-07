# Coding standards

Fetch the external guides from Context7 before applying them. These library IDs are exact, so call `query-docs` directly. One query per rule you are about to cite. Pass `language` as `C#`.

| Guide | Library ID |
|---|---|
| C# Coding Guidelines (Dennis Doomen) | `/dennisdoomen/csharpguidelines` |
| Clean Code .NET | `/thangchung/clean-code-dotnet` |

Ask for the guideline that matches the construct under review. This file wins when it conflicts with either guide.

## This repo

- Composition over inheritance except true is-a (Optimizely `PageData`)
- DRY only inside a module
- Interfaces named by role
- Primary constructors when they only capture dependencies
- Records for DTOs and snapshots
- Domain value types (`Money`, `CustomerSubject`, `InvoiceId`)
- Inject `TimeProvider`
- `IReadOnlyList<T>` for collections leaving a boundary
- Same vocabulary for the same action (`Get`, `List`)
- US English identifiers

## Conflicts — locked choices

| Topic | Choice |
|---|---|
| `_repository` fields | Forbidden |
| Parameter count | Maximum 3 |
| `FooAsync` | Only if `Foo` also exists |
| Early return | Guards yes |
| Project layout | Feature assemblies |
| `var` | Only when type is evident |
| Braces | New line |
| New types | `internal sealed` unless another assembly must use the type |

## Tests

xUnit. `InternalsVisibleTo` for domain types.
