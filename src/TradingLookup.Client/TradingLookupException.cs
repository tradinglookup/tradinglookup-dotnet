using System;
using System.Net;

namespace TradingLookup.Client
{
    /// <summary>
    /// Exception raised when a TradingLookup open-data HTTP request or payload parse fails.
    /// </summary>
    public sealed class TradingLookupException : Exception
    {
        /// <summary>
        /// Initializes a new instance of <see cref="TradingLookupException"/>.
        /// </summary>
        /// <param name="message">Human-readable error description.</param>
        /// <param name="statusCode">Optional HTTP status code returned by the server.</param>
        /// <param name="requestUrl">Optional target URL that produced the error.</param>
        /// <param name="innerException">Optional inner exception.</param>
        public TradingLookupException(
            string message,
            HttpStatusCode? statusCode = null,
            string? requestUrl = null,
            Exception? innerException = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            RequestUrl = requestUrl;
        }

        /// <summary>
        /// Gets the HTTP status code associated with the failure, when available.
        /// </summary>
        public HttpStatusCode? StatusCode { get; }

        /// <summary>
        /// Gets the URL requested when the failure occurred.
        /// </summary>
        public string? RequestUrl { get; }
    }
}
