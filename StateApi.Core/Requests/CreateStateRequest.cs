using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StateApi.Core.Requests
{
    public sealed class CreateStateRequest
    {
        public int? Id { get; set; }
        [Required] public string? Name { get; init; }

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string? Code { get; init; }

        public string? Action { get; init; }
    }
}
