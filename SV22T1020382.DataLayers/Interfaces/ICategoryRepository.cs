using SV22T1020382.Models.Catalog;
using SV22T1020382.Models.Common;

namespace SV22T1020382.DataLayers.Interfaces
{
    public interface ICategoryRepository
    {
        Task<PagedResult<Category>> ListAsync(PaginationSearchInput input);

        Task<Category?> GetAsync(int categoryID);

        Task<int> AddAsync(Category data);

        Task<bool> UpdateAsync(Category data);

        Task<bool> DeleteAsync(int categoryID);

        Task<bool> IsUsedAsync(int categoryID);
    }
}