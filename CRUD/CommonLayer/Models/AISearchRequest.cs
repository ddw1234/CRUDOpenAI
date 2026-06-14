using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRUD.CommonLayer.Models
{
    public class AISearchRequest
    {
        public string NaturalLanguageQuery { get; set; }
    }

    public class AISearchResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ReadInformation> Results { get; set; }
    }

    public class QueryParameter
    {
        public string Field { get; set; }
        public string Operator { get; set; }
        public object Value { get; set; }
    }
}
