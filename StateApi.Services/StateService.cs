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

        public StateDto GetStateById(int id)
        {
            var state = _dbContext.State
                .FirstOrDefault(c => c.Id == id);
            if (state is not null)
            {
                return new StateDto(
                    state.Id,
                    state.Name,
                    state.Code
                    );
            }
            throw new KeyNotFoundException($"Book with id {id} not found");
        }

        public StateDto? CreateState(CreateStateRequest request)
        {
            try
            {
                State? state = _dbContext.State.FirstOrDefault(s => s.Code == request.Code);
                if (state is not null)
                // Result.Conflict("State with code {request.Code} already exists.");
                {
                    throw new ConflictException($"State with code {request.Code} already exists.");
                }

                state = new State { Name = request.Name, Code = request.Code };

                _dbContext.State.Add(state);
                _dbContext.SaveChanges();

                return new StateDto(state.Id, state.Name, state.Code);
            }
            catch (ConflictException ex)
            {
                _logger.LogError(ex, "Error while creating a state with name {stateName}. Some conflicts occured.",
                    request.Name);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Error while creating a state with name {stateName}. Problem in execution of sql query.",
                    request.Name);
            }
            catch (Exception e)
            {
                // _logger.LogError(e, "Error while creating a state with name {stateName} {code}.", request.Name,
                //     request.Code);
                _logger.LogError(e, "Error while creating a state with name {@state}.", request);
            }

            return null;
        }
        public StateDto? UpdateState(int id, CreateStateRequest request)
        {
            try
            {
                State? state = _dbContext.State.Find(id);

                if (state is null)
                {
                    return null;
                }

                state.Name = request.Name;
                state.Code = request.Code;

                _dbContext.SaveChanges();

                return new StateDto(state.Id, state.Name, state.Code);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error while creating a state with name {stateName} {code}.", request.Name,
                    request.Code);
                // _logger.LogError(e, "Error while updating a state {@state}.", request);
                return null;
            }
        }
    }
}
