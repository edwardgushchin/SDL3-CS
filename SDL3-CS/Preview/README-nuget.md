# SDL3-CS 3.5.2-preview.1

This preview targets SDL 3.5.2. Install the managed wrapper and the native
package for your platform. Use the versions below together. The wrapper
supports .NET 8, 9, 10 and 11.

| Package family | Version |
|----------------|---------|
| `SDL3-CS` | `3.5.2-preview.1` |
| `SDL3-CS.<Platform>` | `3.5.2-preview.1` |
| `SDL3-CS.<Platform>.Image` | `3.4.10.12-preview.1` |
| `SDL3-CS.<Platform>.Mixer` | `3.2.6.1-preview.1` |
| `SDL3-CS.<Platform>.TTF` | `3.2.2.17-preview.1` |
| `SDL3-CS.<Platform>.Net` | `3.2.0.1-preview.1` |
| `SDL3-CS.<Platform>.Shadercross` | `3.0.0.17-preview.1` |

## Install on Windows

For other platforms, replace `Windows` in the package IDs with `Linux`,
`MacOS`, `Android`, `iOS` or `tvOS`. Specify each version explicitly so
NuGet selects the preview.

```bash
dotnet add package SDL3-CS --version 3.5.2-preview.1
dotnet add package SDL3-CS.Windows --version 3.5.2-preview.1
```

Install only the add-ons your application uses.

```bash
dotnet add package SDL3-CS.Windows.Image --version 3.4.10.12-preview.1
dotnet add package SDL3-CS.Windows.Mixer --version 3.2.6.1-preview.1
dotnet add package SDL3-CS.Windows.TTF --version 3.2.2.17-preview.1
dotnet add package SDL3-CS.Windows.Net --version 3.2.0.1-preview.1
dotnet add package SDL3-CS.Windows.Shadercross --version 3.0.0.17-preview.1
```

To require these exact versions on every restore, use brackets in your project file.

```xml
<ItemGroup>
  <PackageReference Include="SDL3-CS" Version="[3.5.2-preview.1]" />
  <PackageReference Include="SDL3-CS.Windows" Version="[3.5.2-preview.1]" />
</ItemGroup>
```

See the [Preview API reference](https://github.com/edwardgushchin/SDL3-CS/wiki/Preview-API-Reference)
and [release notes](https://github.com/edwardgushchin/SDL3-CS/releases/tag/v3.5.2-preview.1).
