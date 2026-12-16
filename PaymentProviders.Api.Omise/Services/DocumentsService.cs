using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Omise.Models;
using PaymentProviders.Api.Omise.Transport;
using Refit;

namespace PaymentProviders.Api.Omise.Services;

public sealed partial class DocumentsService
{
    private readonly OmiseTransport _transport;

    internal DocumentsService(OmiseTransport transport) => _transport = transport;

    /// <summary>Upload a document. Attaches the file to the open dispute matching :id as a multipart request. The stream is read to its end and is not closed.</summary>
    public Task<OmiseResponse<Document>> CreateAsync(string id, Stream content, string fileName, string contentType = "application/octet-stream", OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DocumentsApi.Create(id, new StreamPart(content, fileName, contentType), _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a document. Returns the document matching :document_id.</summary>
    public Task<OmiseResponse<Document>> GetAsync(string id, string documentId, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DocumentsApi.Get(id, documentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Destroy a document. Destroys the document matching :document_id belonging to dispute matching :id. Dispute status must be open.</summary>
    public Task<OmiseResponse<Document>> DeleteAsync(string id, string documentId, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DocumentsApi.Delete(id, documentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List documents. Returns a list of documents belonging to the dispute.</summary>
    public Task<OmiseResponse<DocumentList>> ListAsync(string id, DocumentsListOptions? options = null, OmiseRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DocumentsApi.List(id, OmiseQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
