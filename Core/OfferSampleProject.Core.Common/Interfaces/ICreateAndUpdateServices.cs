using Microsoft.AspNetCore.JsonPatch;

using OfferSampleProject.Core.Common.Base;

namespace OfferSampleProject.Core.Common.Interfaces;
public interface ICreateAndUpdateServices<TResponse, TRequest>
    where TRequest : class
    where TResponse : BaseModel
{
    Task<ResponseBase<TResponse>> Create(TRequest rData, CancellationToken cancellationToken);
    Task<ResponseBase<TResponse>> UpdateWithPatch(string id, CancellationToken cancellationToken, JsonPatchDocument<TResponse> rData);
}