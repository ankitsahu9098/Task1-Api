using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StateApi.Persistance
{
    public sealed class State
    {

        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }

    }
}
