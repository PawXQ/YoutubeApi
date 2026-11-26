using HttpUtility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi.Model;

namespace YoutubeApi.Interface
{
    public interface ISearch : IBaseApi
    {
        //1. SearchVideo
        Task<ResponseResult<SearchVideo>> SearchVideoAsync(string query, string publishedAfter, string videoDuration = "any", string searchType = "video", string VideoDefinition = "any", string VideoType = "any");

        //10. GetPublishVideo
        Task<ResponseResult<GetPublishVideo>> GetPublishVideoAsync();
    }
}
