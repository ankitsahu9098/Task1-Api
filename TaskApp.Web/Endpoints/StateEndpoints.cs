using Microsoft.AspNetCore.Http.HttpResults;
using StateApi.Core.Dtos;
using StateApi.Core.Requests;
using StateApi.Persistance;
using StateApi.Services;

namespace TaskApp.Web.Endpoints
{
    public static class StateEndpoints
    {
        public static IEndpointRouteBuilder MapStateGroup(this IEndpointRouteBuilder endpoints)
        {
            return endpoints
                .MapMasterGroup()
                .MapGroup("state");
        }

        public static IEndpointRouteBuilder MapStateEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            IEndpointRouteBuilder statesGroup = endpoints.MapStateGroup();

            statesGroup.MapGet("", GetStates);
            statesGroup.MapGet("{id:int}", GetStateById);
            statesGroup.MapPost("", AddState);
            statesGroup.MapPut("{id:int}", UpdateState);

            return endpoints;
        }

        private static Ok<IEnumerable<StateDto>> GetStates(StateService service)
        {
            IEnumerable<StateDto> list = service.GetStateList();
            return TypedResults.Ok(list);
        }
        private static Ok<StateDto> GetStateById(StateService service, int id)
        {
            StateDto? state = service.GetStateById(id);

            return TypedResults.Ok(state);
        }
        private static Ok<StateDto> AddState(StateService service, CreateStateRequest request)
        {
            return TypedResults.Ok(service.CreateState(request));
        }

        private static IResult UpdateState(StateService service, int id, CreateStateRequest request)
        {
            StateDto? stateDto = service.UpdateState(id, request);

            return stateDto is null ? TypedResults.NotFound() : TypedResults.Ok(stateDto);
        }

    }
}
