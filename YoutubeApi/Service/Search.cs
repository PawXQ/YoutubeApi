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
    internal class Search : ISearch
    {
        IHttpRequest HttpRequest { get; set; }

        public string URL => "search";

        public Search(IHttpRequest httpRequest)
        {
            HttpRequest = httpRequest;
        }

        public Task<ResponseResult<GetPublishVideo>> GetPublishVideoAsync()
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>
            {
                { "part", "snippet" },
                { "forMine", "true" },
                { "type", "video" },
            };

            return HttpRequest.GetAsync<GetPublishVideo>(URL, urlParam);
        }

        public Task<ResponseResult<SearchVideo>> SearchVideoAsync(string query, string publishedAfter, string videoDuration = "any", string searchType = "video", string VideoDefinition = "any", string VideoType = "any")
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>
            {
                { "part", "snippet" },
                { "q", query },
                { "maxResults", "50"},
                { "videoDuration", videoDuration},
                { "type", searchType},
                { "videoDefinition", VideoDefinition},
                { "videoType", VideoType},
            };

            if (!string.IsNullOrEmpty(publishedAfter))
            {
                urlParam.Add("publishedAfter", publishedAfter);
            }

            return HttpRequest.GetAsync<SearchVideo>(URL, urlParam);
        }
    }
}
