# NuGet

* Use the command below to publish NuGet packages of this project to a local NuGet source (in root directory):

```
nuget add -Source "path\to\your\local\nuget\store" .\Abstractions.Core\bin\Debug\selaskar.Abstractions.Core.[CurrentVersionNumber]-alpha.nupkg
```

## To-Does

- [ ] This package uses manual versioning.

When you make meaningful changes to the package, please increase the Version number in the project file (.csproj).
Otherwise, a newer version of the package will not be created and pushed to the NuGet feed by the build pipeline.

- [ ] `nuget push -Source [PackageSourceName] -ApiKey a .\Abstractions.Core\bin\Release\selaskar.Abstractions.Core.[CurrentVersionNumber].nupkg`
