using CRUD.CommonLayer.Models;
using System.Threading.Tasks;

namespace CRUD.ServiceLayer
{
    public interface IAISearchSL
    {
        public Task<AISearchResponse> SearchWithNaturalLanguage(AISearchRequest request);
    }
}
