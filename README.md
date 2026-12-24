# convert-file

Petite application de bureau **WPF** (C#, .NET Framework) permettant de charger un fichier et de le convertir vers un autre format. Les formats sont décrits par des classes implémentant l'interface `IType`, découvertes par réflexion au démarrage ; à ce stade, seuls les formats image **BMP** et **JPEG** sont implémentés.

Ancien projet personnel (2019), conservé à titre d'archive.

> **Pour convertir des fichiers aujourd'hui**, voir plutôt [File Converter](https://github.com/Tichau/FileConverter) de Tichau : un outil libre pour Windows, intégré au clic droit de l'explorateur, qui couvre ce que ce projet visait.

## Build

- Windows + .NET Framework 4.6.1
- Ouvrir `ConvertFile.sln` dans Visual Studio et lancer le projet `ConvertFile` (ou `msbuild ConvertFile.sln`).

## Techno

C# / WPF (.NET Framework 4.6.1), System.Drawing, log4net.
