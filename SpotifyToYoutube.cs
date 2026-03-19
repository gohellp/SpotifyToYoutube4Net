using SpotifyAPI.Web;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Google.Apis.YouTube.v3.Data;
using System.Text.RegularExpressions;

namespace SpotifyToYoutube4Net
{
    public class SpotifyToYoutube
    {

        private readonly SpotifyClient _spotify;
        private readonly YouTubeService _youtube;

        /// <summary>
        /// Module constructor with: Spotify's <paramref name="spotifyClientId">clientId</paramref> and <paramref name="spotifyClientSecret">clientSecret</paramref>
        /// </summary>
        /// <param name="youtubeApiKey">YoutubeAPIKey, see <see href="https://developers.google.com/api-client-library/dotnet/get_started?hl=ru">how to get</see></param>
        /// <param name="spotifyClientId"></param>
        /// <param name="spotifyClientSecret"></param>
        public SpotifyToYoutube(string youtubeApiKey, string spotifyClientId, string spotifyClientSecret)
        {
            var config = SpotifyClientConfig
                .CreateDefault()
                .WithAuthenticator(new ClientCredentialsAuthenticator(spotifyClientId, spotifyClientSecret));
            _spotify = new SpotifyClient(config);
            _youtube = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = youtubeApiKey,
                ApplicationName = this.GetType().ToString()
            });
        }

        /// <summary>
        /// Module constructor with: Spotify's <paramref name="spotifyToken">token</paramref>
        /// </summary>
        /// <param name="youtubeApiKey">YoutubeAPIKey, see <see href="https://developers.google.com/api-client-library/dotnet/get_started?hl=ru">how to get</see></param>
        /// <param name="spotifyToken"></param>
        public SpotifyToYoutube(string youtubeApiKey, string spotifyToken)
        {
            var config = SpotifyClientConfig
                .CreateDefault()
                .WithToken(spotifyToken);
            _spotify = new SpotifyClient(config);
            _youtube = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = youtubeApiKey,
                ApplicationName = this.GetType().ToString()
            });

        }


        /// <summary>
        /// Convert Spotify track url to Youtube video url
        /// </summary>
        /// <param name="url">Spotify track url</param>
        /// <returns>Youtube url</returns>
        public async Task<string> ConvertTrack(string url)
        {
            if (!Regex.IsMatch(url, @"^((?:https?:\/\/)?open\.spotify\.com\/track)|(spotify\:track\:)"))
            {
                throw new ArgumentException("This is not a Spotify track link");
            }
            Match mathes = Regex.Match(url, @"((?:(?:https?:\/\/)?open\.)?spotify(?:\.com)?(?:\/|\:)track(?:\/|\:))([\p{L}+:/\d.]+)(\?si\=[\p{L}+:/\d.]+)?");

            var track = await _spotify.Tracks.Get(mathes.Groups[2].Value);

            if (track == null)
            {
                throw new ArgumentNullException(nameof(track));
            }

            var searchListRequest = _youtube.Search.List("snippet");
            searchListRequest.MaxResults = 10;
            searchListRequest.Type = "video";
            searchListRequest.VideoCategoryId = "10";
            searchListRequest.Q = $"{track.Artists[0].Name} {track.Name}";
            SearchListResponse searchListResponse = await searchListRequest.ExecuteAsync();

            return "https://www.youtube.com/watch?v=" + searchListResponse.Items[0].Id.VideoId;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url">Spotify playlist url</param>
        /// <returns>List of Youtube urls or null if playlist is empty</returns>
        public async Task<List<string>?> ConvertPlaylist(string url)// 
        {
            if (!Regex.IsMatch(url, @"^(?:https?:\/\/)?open\.spotify\.com\/playlist"))
            {
                throw new Exception("This is not a Spotify playlist link");
            }
            Match mathes = Regex.Match(url, @"((?:(?:https?:\/\/)?open\.)?spotify(?:\.com)?(?:\/|\:)playlist(?:\/|\:))([\p{L}+:/\d.]+)(\?si\=[\p{L}+:/\d.]+)?");

            var playlist = await _spotify.Playlists.GetItems(mathes.Groups[2].Value);

            if (playlist.Items!.Count == 0)
            {
                return null;
            }


            var tracks = new List<string>();

            foreach (var item in playlist.Items)
            {
                if (item.Track.Type == ItemType.Track && !item.IsLocal)
                {
                    FullTrack track = (FullTrack)item.Track;

                    tracks.Add(await ConvertTrack(track.Uri));
                }
            }

            return tracks;

        }
    }
}