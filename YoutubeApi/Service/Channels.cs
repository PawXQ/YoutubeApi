using HttpUtility.Interface;
using HttpUtility.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi.Interface;
using YoutubeApi.Model;

namespace YoutubeApi.Service
{
    internal class Channels : IChannels
    {
        IHttpRequest HttpRequest { get; set; }

        public string URL => "channels";

        public Channels(IHttpRequest httpRequest)
        {
            HttpRequest = httpRequest;
        }


        public Task<ResponseResult<GetChannelsInfo>> GetChannelsInfoAsync(string channelsId = null, string mine = "true")
        {
            Dictionary<string, string> urlParam = new Dictionary<string, string>();
            if (channelsId == null) { urlParam.Add("mine", "true"); }
            if (channelsId != null) { urlParam.Add("id", channelsId); }

            urlParam.Add("part", "snippet,statistics");

            return HttpRequest.GetAsync<GetChannelsInfo>(URL, urlParam);
        }
    }
}
