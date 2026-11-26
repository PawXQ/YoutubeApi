using HttpUtility.Interface;
using HttpUtility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi.Interface;
using YoutubeApi.Model;

namespace YoutubeApi.Service
{
    internal class PlayListItem : IPlayListItem
    {
        IHttpRequest HttpRequest { get; set; }

        public string URL => "playlistItems";

        public PlayListItem(IHttpRequest httpRequest)
        {
            HttpRequest = httpRequest;
        }

        public Task<ResponseResult<AddVideoItem>> AddVideoItemAsync(string playlistId, string videoId)
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>
            {
                { "part", "snippet" },
            };

            var input = new
            {
                snippet = new
                {
                    playlistId,
                    resourceId = new
                    {
                        kind = "youtube#video",
                        videoId
                    }
                }
            };

            return HttpRequest.PostAsync<AddVideoItem>(URL, input, urlParam);
        }

        public Task<ResponseResult<GetPlayListVideoItemsInfo>> GetPlayListVideoItemInfoAsync(string playlistId)
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>
            {
                { "part", "snippet" },
                { "playlistId", playlistId },
                { "maxResults", "50"},
            };

            return HttpRequest.GetAsync<GetPlayListVideoItemsInfo>(URL, urlParam);
        }

        public Task<ResponseResult> DeleteVideoItemAsync(string id)
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>
            {
                { "id", id },
            };

            return HttpRequest.DeleteAsync(URL, urlParam);
        }
    }
}
