using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TakwinFC.Infrastructure.RequestFeatures
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; set; }
        public MetaData MetaData { get; set; }
    }
}
