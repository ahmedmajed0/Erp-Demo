using Common.Enumerations.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.GeneralModels.ResultModels
{
    public class OperationResult
    {
        public Guid Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }
        public AlertType Alert { get; set; }
    }
}
