using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.ResultModels
{
    public class SaveResult
    {
        public bool Success { get; set; }
        public Guid Id { get; set; }
    }
}
