using Common.Enumerations.User;
using Resources;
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

        // -----------------------------
        // SUCCESS RESULT
        // -----------------------------
        public static OperationResult SuccessResult(string? message = null)
        {
            return new OperationResult
            {
                Success = true,
                Message = message,
            };
        }

        /// <summary>
        /// SUCCESS RESULT with id
        /// </summary>
        public static OperationResult SuccessResult(Guid id, string? message = null)
        {
            return new OperationResult
            {
                Id = id,
                Success = true,
                Message = message,
            };
        }


        // -----------------------------
        // ERROR RESULT (one message)
        // -----------------------------
        public static OperationResult FailureResult(string? errorMessage = null)
        {
            return new OperationResult
            {
                Success = false,
                Message = errorMessage,
            };
        }

        // -----------------------------
        // ERROR RESULT (multiple errors)
        // -----------------------------
        public static OperationResult FailureResult(IEnumerable<string> errors)
        {
            return new OperationResult
            {
                Success = false,
                Errors = errors,
            };
        }

    }
}
