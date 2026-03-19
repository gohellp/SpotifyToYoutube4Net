# SpotifyToYoutube4Net

Spotify to Youtube module that converts (searches for) a Spotify link into a Youtube link

## Install a package
1. Open a command line and switch to the directory that contains your project file.

1. Use the following command to install a NuGet package:

	```powershell
	dotnet add package SpotifyToYoutube4Net
	```

1. After the command completes, you can open the project file to see the package reference.

   For example, open the *.csproj* file to see the added `SpotifyToYoutube4Net` package reference:

	```xml
	<ItemGroup>
	  <PackageReference Include="SpotifyToYoutube4Net" Version="1.1.0" />
	</ItemGroup>
	```

## Usage

1. Add module:
   ```csharp
   using SpotifyToYoutube4Net;
   ```
2. Converting:
	
	Athorisation:
	```csharp	
	var Converter = new SpotifyToYoutube("REPLACE_ME_YoutubeAPIKey", "REPLACE_ME_SpotifyClientID", "REPLACE_ME_SpotifyClientSecret");
	```
	or:
	```csharp
	var Converter = new SpotifyToYoutube("REPLACE_ME_YoutubeAPIKey", "REPLACE_ME_SpotifyToken");
	```

	Track:	```csharp
	string youtubeLink = await Converter.ConvertTrack("https://open.spotify.com/track/4cOdK2wGLETKBW3PvgPWqT?si=1d5c0c73f2e74db4");

	Console.WriteLine(youtubeLink);
	```

	Playlist:
	```csharp
	var youtubeLinks = await Converter.ConvertPlaylist("https://open.spotify.com/playlist/5LNJmXPclDxbncKlzqYVdw?si=ae3c61627b4c4dec")

	foreach(string youtubeLink in youtubeLinks)
	{
		Console.WriteLine(youtubeLink);
	}
	```

## Contributing

Pull requests are welcome. For major changes, please open an issue first
to discuss what you would like to change.

Please make sure to update tests as appropriate.

## License

[MIT](https://choosealicense.com/licenses/mit/)