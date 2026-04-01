using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StateApi.Core.Dtos;
using StateApi.Core.Requests;
using StateApi.Persistance;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StateApi.Services
{
    public sealed class StateService
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<StateService> _logger;

        public StateService(AppDbContext dbContext, ILogger<StateService> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _logger = logger;
        }
        public IEnumerable<StateDto> GetStateList()
        {
            IList<StateDto> states = _dbContext.State
                .Select(state => new StateDto(state.Id, state.Name, state.Code))
                .ToArray();

            return new ReadOnlyCollection<StateDto>(states);
        }


        public bool ManageStates(List<CreateStateRequest> requests)
        {


            try
            {
                var dbStates = _dbContext.State.ToDictionary(s => s.Id);

                var incomingIds = requests
                    .Where(r => r.Id.HasValue)
                    .Select(r => r.Id!.Value)
                    .ToHashSet();

                var toDelete = dbStates.Values
                    .Where(s => !incomingIds.Contains(s.Id))
                    .ToList();

                _dbContext.State.RemoveRange(toDelete);

                foreach (var row in requests)
                {
                    if (string.IsNullOrWhiteSpace(row.Name) || string.IsNullOrWhiteSpace(row.Code))
                        continue;

                    if (row.Id.HasValue && dbStates.TryGetValue(row.Id.Value, out var existing))
                    {
                        existing.Name = row.Name;
                        existing.Code = row.Code;
                    }
                    else
                    {
                        var newState = new State
                        {
                            Name = row.Name,
                            Code = row.Code
                        };
                        _dbContext.State.Add(newState);
                    }
                }

                _dbContext.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk state operation {@requests}", requests);
                return false;
            }
        }



    }
}
