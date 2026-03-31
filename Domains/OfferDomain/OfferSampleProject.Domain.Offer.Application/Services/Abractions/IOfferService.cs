using OfferSampleProject.Core.Common.Base;
using OfferSampleProject.Core.Common.Interfaces;
using OfferSampleProject.Domain.Offer.Libraries.Models;

namespace OfferSampleProject.Domain.Offer.Application.Services.Abractions;

public interface IOfferService : ICreateAndUpdateServices<OfferModel, OfferCreateOrUpdateModel>
{
    #region Admin only
    Task<ResponseBase<IEnumerable<OfferListModel>>> GetDataByFilterForAdmin(OfferFilterModel request);
    Task<ResponseBase<OfferListModel>> GetSingleDataByFilterForAdmin(OfferFilterModel request);
    Task<ResponseBase<OfferListModel>> GetSingleDataByIdForAdmin(string id);
    #endregion
    Task<ResponseBase<OfferModel>> GetSingleDataByIdForUser(string id);
    Task<ResponseBase<IEnumerable<OfferModel>>> GetMyOfferData(OfferFilterModel request);
    Task<ResponseBase<OfferModel>> Update(string id, OfferCreateOrUpdateModel rData, CancellationToken cancellationToken);
}