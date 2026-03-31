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
        [Required] public required string Name { get; init; }

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public required string Code { get; init; }
    }
}
