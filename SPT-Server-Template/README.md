# SPT Server Mod Base Template

On first download:
Example
```
.\pack.ps1
dotnet new spt-servermod -n BackpackSizer --SptRoot "D:\SPT\SPT" --Author "MadManBeavis"
dotnet build .\BackpackSizer\src\BackpackSizer.csproj -c Debug
```

Create With:
```
dotnet new install ./ServerMod.Template
dotnet new spt-servermod -MyServerMod --SptRoot "C:\PATH\TO\SPT\SPT" --Author "YourName"
```

Debug with in IDE Debugging:
```
dotnet build ./MyServrMod/src/MyServerMod.csproj -c Debug
```