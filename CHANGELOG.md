# Changelog

## 9.0.0

### Enhancements

- [#1306: [2026-11-10] Upgrade from Microsoft.Build.Utilities.Core 17.8.x to 18.0.x](https://github.com/adamralph/minver/issues/1306)
- [#1411: **[BREAKING]** Target .NET 11 and remove .NET 8 and .NET 9 targets](https://github.com/adamralph/minver/pull/1411)
- [#1430: update NuGet.Versioning from 7.3.0 to 8.0.1](https://github.com/adamralph/minver/pull/1430)
- [#1431: update System.CommandLine from 2.0.12 to 3.0.1](https://github.com/adamralph/minver/pull/1431)

### Other

- [#1343: **[BREAKING]** Remove MinVerDefaultPreReleasePhase](https://github.com/adamralph/minver/issues/1343)

## 8.0.0

### Enhancements

- [#1238: Include SBOM in packages](https://github.com/adamralph/minver/pull/1238)
- [#1283: Bump NuGet.Versioning from 7.0.1 to 7.3.0](https://github.com/adamralph/minver/pull/1283)

### Other

- [#1245: **[BREAKING]** Fail when default pre-release phase is provided](https://github.com/adamralph/minver/pull/1245)

## 7.0.0

### Enhancements

- [#325: **[BREAKING]** Switch to System.CommandLine](https://github.com/adamralph/minver/issues/325)
- [#1188: Upgrade Microsoft.Build.Utilities.Core from 17.0.1 to 17.8.43](https://github.com/adamralph/minver/pull/1188)
- [#1209: Run Git async](https://github.com/adamralph/minver/pull/1209)

## 6.1.0

### Enhancements

- [#1113: Bump NuGet.Versioning from 6.11.0 to 7.0.1](https://github.com/adamralph/minver/issues/1113)
- [#1120: Target .NET 9 and .NET 10](https://github.com/adamralph/minver/issues/1120)

## 6.0.0

### Enhancements

- [#983: Bump McMaster.Extensions.CommandLineUtils from 4.1.0 to 4.1.1](https://github.com/adamralph/minver/pull/983)
- [#999: **[BREAKING]** Tagged version wins even if MinVerMinimumMajorMinor is higher](https://github.com/adamralph/minver/issues/999)
- [#1021: MSBuild caching](https://github.com/adamralph/minver/pull/1021)
- [#1034: Respect DOTNET\_HOST\_PATH if set](https://github.com/adamralph/minver/pull/1034)
- [#1112: Bump NuGet.Versioning from 6.8.0 to 6.11.0](https://github.com/adamralph/minver/issues/1112)

## 5.0.0

### Enhancements

- [#866: **[BREAKING]** Do not include MinVerBuildMetadata in PackageVersion](https://github.com/adamralph/minver/issues/866)
- [#909: Bump McMaster.Extensions.CommandLineUtils from 4.0.2 to 4.1.0](https://github.com/adamralph/minver/pull/909)
- [#928: Target .NET 8](https://github.com/adamralph/minver/pull/928)
- [#1111: Bump NuGet.Versioning from 6.4.0 to 6.8.0](https://github.com/adamralph/minver/issues/1111)

## 4.3.0

### Enhancements

- [#699: Target .NET 7](https://github.com/adamralph/minver/pull/699)
- [#839: replace default pre-release phase with default pre-release identifiers](https://github.com/adamralph/minver/pull/839)
- [#841: Bump McMaster.Extensions.CommandLineUtils from 4.0.1 to 4.0.2](https://github.com/adamralph/minver/pull/841)
- [#1110: Bump NuGet.Versioning from 6.2.1 to 6.4.0](https://github.com/adamralph/minver/issues/1110)

## 4.2.0

### Enhancements

- [#774: Bump NuGet.Versioning from 6.2.0 to 6.2.1](https://github.com/adamralph/minver/pull/774)
- [#779: Produce an MSBuild error when Git is not present in PATH](https://github.com/adamralph/minver/issues/779)

## 4.1.0

### Enhancements

- [#767: Target .NET 6](https://github.com/adamralph/minver/issues/767)

## 4.0.0

### Enhancements

- [#720: **[BREAKING]** Restrict versions to SemVer 2.0 only](https://github.com/adamralph/minver/pull/720)

## 3.1.0

### Enhancements

- [#653: Bump McMaster.Extensions.CommandLineUtils from 3.1.0 to 4.0.0](https://github.com/adamralph/minver/pull/653)
- [#697: Option to ignore height](https://github.com/adamralph/minver/issues/697)

## 3.0.0

### Enhancements

- [#549: add README.md to packages](https://github.com/adamralph/minver/pull/549)
- [#586: **[BREAKING]** Target .NET Core 3.1 and remove .NET Core 2.1 target](https://github.com/adamralph/minver/pull/586)

### Fixed bugs

- [#542: source stepping doesn't work](https://github.com/adamralph/minver/pull/542)
- [#589: **[BREAKING]** An empty working directory argument or option (deprecated) is ignored in minver-cli](https://github.com/adamralph/minver/pull/589)
- [#665: Cannot set auto-increment to patch in the command-line tool when the env var is set to something else](https://github.com/adamralph/minver/issues/665)
- [#666: Cannot set verbosity to info in the command-line tool when the env var is set to something else](https://github.com/adamralph/minver/issues/666)
- [#682: Packages are redundantly recreated](https://github.com/adamralph/minver/issues/682)
- [#683: Packages are not cleaned](https://github.com/adamralph/minver/issues/683)

### Other

- [#451: **[BREAKING]** Remove deprecated working directory option from minver-cli](https://github.com/adamralph/minver/issues/451)

## 2.5.0

### Enhancements

- [#477: Bump McMaster.Extensions.CommandLineUtils from 3.0.0 to 3.1.0](https://github.com/adamralph/minver/pull/477)

### Fixed bugs

- [#479: MinVerPreRelease terminates before the first hyphen in the pre-release identifiers](https://github.com/adamralph/minver/issues/479)
- [#480: MinVerBuildMetadata terminates before the first plus sign in the build metadata identifiers](https://github.com/adamralph/minver/issues/480)

## 2.4.0

### Enhancements

- [#395: clarify that MINVER1001 refers to a Git working directory](https://github.com/adamralph/minver/pull/395)
- [#436: Accept working directory as an optional argument in minver-cli](https://github.com/adamralph/minver/issues/436)
- [#447: align error message for invalid verbosity value](https://github.com/adamralph/minver/pull/447)
- [#450: Use environment variables in minver-cli](https://github.com/adamralph/minver/issues/450)

## 2.3.1

### Fixed bugs

- [#377: first root commit is not used](https://github.com/adamralph/minver/pull/377)
- [#378: first tag with a given version is not used](https://github.com/adamralph/minver/pull/378)

## 2.3.0

### Enhancements

- [#347: Support .NET Core SDK 3.1.300 and later](https://github.com/adamralph/minver/pull/347)

## 2.2.0

### Enhancements

- [#312: upgrade to SourceLink 1.0.0](https://github.com/adamralph/minver/pull/312)
- [#313: upgrade McMaster.Extensions.CommandLineUtils from 2.3.4 to 2.4.4](https://github.com/adamralph/minver/pull/313)
- [#319: Simpler, more accurate exception message when Git is not present in PATH](https://github.com/adamralph/minver/pull/319)

## 2.1.0

### Enhancements

- [#303: Allow disabling MinVer](https://github.com/adamralph/minver/pull/303)

## 2.0.0

### Enhancements

- [#244: Allow running on machines with only later versions of .NET Core than 2.x](https://github.com/adamralph/minver/issues/244)
- [#269: Support shallow clones](https://github.com/adamralph/minver/issues/269)

### Fixed bugs

- [#149: Segmentation Fault in Alpine 3.8](https://github.com/adamralph/minver/issues/149)

### Other

- [#256: **[BREAKING]** switch from LibGit2Sharp to Git](https://github.com/adamralph/minver/pull/256)

## 1.2.0

### Enhancements

- [#246: Configurable default pre-release phase](https://github.com/adamralph/minver/issues/246)
- [#253: Update SourceLink to 1.0.0-beta2-19367-01](https://github.com/adamralph/minver/issues/253)

## 1.1.0

### Enhancements

- [#209: Suppress NU5105 in consuming projects](https://github.com/adamralph/minver/issues/209)
- [#212: Option to increment minor or major version instead of patch](https://github.com/adamralph/minver/issues/212)

### Fixed bugs

- [#217: MinVer can fail if internal item groups are already populated](https://github.com/adamralph/minver/issues/217)

## 1.0.0

### Enhancements

- [#1: Determine version for a commit](https://github.com/adamralph/minver/issues/1)
- [#2: Default version when there no commits](https://github.com/adamralph/minver/issues/2)
- [#3: MSBuild integration](https://github.com/adamralph/minver/issues/3)
- [#28: Default version when the directory is not a Git repository](https://github.com/adamralph/minver/issues/28)
- [#49: Tag prefixes](https://github.com/adamralph/minver/pull/49)
- [#57: add verbose logging option](https://github.com/adamralph/minver/pull/57)
- [#63: Specify the minimum major and minor version](https://github.com/adamralph/minver/issues/63)
- [#94: tool package](https://github.com/adamralph/minver/issues/94)
- [#109: Output the version number parts as properties](https://github.com/adamralph/minver/issues/109)
- [#116: Set assembly version and file version](https://github.com/adamralph/minver/issues/116)
- [#147: Output all properties at detailed level](https://github.com/adamralph/minver/issues/147)
- [#151: debug/detailed level message when MinVerMajorMinor is redundant](https://github.com/adamralph/minver/issues/151)
- [#154: MinVerPreRelease and MinVerBuildMetadata output variables](https://github.com/adamralph/minver/issues/154)
- [#170: Hide version from console when MSBuild log level is quiet/minimal/normal](https://github.com/adamralph/minver/issues/170)
- [#180: Add MinVerVersionOverride property to simplify usage of both MinVer and minver-cli in the same build](https://github.com/adamralph/minver/issues/180)
- [#193: Log info message when no version tags are found](https://github.com/adamralph/minver/issues/193)
- [#194: Log all ignored tags for a commit](https://github.com/adamralph/minver/issues/194)
