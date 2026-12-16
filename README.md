[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.Tellico?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.Tellico?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Tellico/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.Tellico/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Tellico/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.Tellico/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Tellico/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Tellico

This plugin lets SkyCD open collections saved by [Tellico](https://tellico-project.org/), a free
program for keeping track of what you own: books, music, videos, coins and other things you collect.
With the plugin installed, a Tellico file opens as an ordinary SkyCD catalog: one entry per item the
file records, carrying the details Tellico stored, such as the author, the year and a rating, and you
can search them like any other catalog. SkyCD opens both Tellico's `.tc` collection files and the
plain text XML export of a collection. Importing is read-only: SkyCD never changes the original file
and cannot save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Tellico" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.Tellico.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Tellico/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the plugin assembly and its `.deps.json`
   from `lib/net10.0/` into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**). The package carries no copy of the SkyCD SDK assembly,
   because SkyCD provides that one itself.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The same package is published to the SkyCD GitHub Packages feed, and the marketplace feed lists
every released version, so the marketplace route is the simplest one.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to **Tellico Collection (\*.tc)** or
**All supported files**, and pick a file such as `books.tc`. That file type entry matches both `.tc`
collection files and `.xml` exports. SkyCD loads the file as a catalog. The plugin adds no settings
page and no window of its own.

## What this plugin supports

Every item in the file becomes one entry in the catalog:

- **Names**: an entry takes its name from the item's title, for example `Dune`. An item with no
  title takes its name from the first text value it has, and one with no text at all gets a name
  based on its id.
- **Details on Properties (`Alt+Enter`)**. Every entry carries `TellicoId`, the id the file gave the
  item, plus `TellicoCollection` and `TellicoCollectionType`, the name and type code of the
  collection the item came from, for example `My Books`. Each field the collection defines becomes
  its own property, named after the field with a capital first letter, so a book collection carries
  properties like `Author`, `Pub_year`, `Pages`, `Genre` and `Rating`.
- **Values keep their type**: numbers arrive as numbers, yes/no fields as `true` or `false`, a date
  field also arrives as `<field>Normalized` holding the date as `yyyy-MM-dd` when the file's date
  text is recognizable, and fields that hold several values, such as a list of authors or a track
  list, arrive as lists. A field whose type this plugin does not recognize still imports its values,
  as plain text.
- **Fields this plugin does not know about** are kept under their own name with a `Tellico.` prefix,
  so an unusual field still reaches the catalog.
- **Loan records**: when a collection tracks who borrowed an item, that entry carries `Borrower`,
  `LoanDate` and `DueDate`, plus `LoanUid` when the file gives the loan an id.
- **Covers**: an entry keeps the cover name, plus `CoverFormat` and `CoverDimensions` such as
  `100x150` when the file records them.
- **Several collections in one file** all import into the one catalog, and every entry remembers
  which collection it came from.
- **No sizes**: a Tellico item is something you own, not a file on a disc, so entries carry no file
  size.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original file is never changed.
- **Cover pictures**: only the cover name and the size the file records are imported, never the
  image itself.
- **Old files**: a collection that declares a Tellico file format version below 4 is refused with an
  error message. A collection from a newer Tellico release still opens.
- **Very large files**: the import stops with an error message when a file holds more than 1,000,000
  entries, a `.tc` file holds more than 100,000 files inside it, one of those files is over 256 MiB,
  the unpacked data passes 1 GiB, the content is nested deeper than 256 levels, or a single value is
  longer than 1,048,576 characters.
- **Broken entries**: an entry with no values at all is skipped, and an entry with no id of its own
  gets a made-up one. A file that holds no collection, or that is not a Tellico file, produces an
  error message instead of an empty catalog.
- **Settings on a field definition**: the extra settings a collection keeps on each of its field
  definitions are not imported.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.Tellico/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and its
  tests build from the published `SkyCD.SDK` and `SkyCD.Testing` packages, so no SkyCD checkout is
  needed. Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.Tellico/SkyCD.Plugin.FileFormat.Tellico.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.Tellico.Tests/SkyCD.Plugin.FileFormat.Tellico.Tests.csproj -c Release

  The tests build their own sample Tellico files in memory, so running them needs no Tellico
  installation.

Licensed under [MIT](LICENSE). Bundled dependencies keep their own licenses.