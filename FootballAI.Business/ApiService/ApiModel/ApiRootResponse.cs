using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.ApiService.ApiModel
{
    public class ApiRootResponse<T>
    {
        public List<T> Response { get; set; }
    }
}
