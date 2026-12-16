using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using Refit;

namespace PaymentProviders.Api.Omise.Services.Api;

internal interface IOmiseDocumentsApi
{
    [Get("/disputes/{id}/documents/{documentId}")]
    Task<ApiResponse<Document>> Get(string id, string documentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/disputes/{id}/documents/{documentId}")]
    Task<ApiResponse<Document>> Delete(string id, string documentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Multipart]
    [Post("/disputes/{id}/documents")]
    Task<ApiResponse<Document>> Create(string id, [AliasAs("file")] StreamPart file, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/disputes/{id}/documents")]
    Task<ApiResponse<DocumentList>> List(string id, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
