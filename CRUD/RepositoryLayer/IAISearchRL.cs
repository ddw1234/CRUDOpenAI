using CRUD.CommonLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CRUD.RepositoryLayer
{
    public interface IAISearchRL
    {
        public Task<AISearchResponse> SearchByCustomQuery(string whereClause);
    }
}
