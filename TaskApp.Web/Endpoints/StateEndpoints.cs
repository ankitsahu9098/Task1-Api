using Microsoft.AspNetCore.Http.HttpResults;
using StateApi.Core.Dtos;
using StateApi.Core.Requests;
using StateApi.Persistance;
using StateApi.Services;
using System.Collections.Generic;

namespace TaskApp.Web.Endpoints
{
    public static class StateEndpoints
    {
        public static IEndpointRouteBuilder MapStateGroup(this IEndpointRouteBuilder endpoints)
        {
            return endpoints
                .MapMasterGroup()
                .MapGroup("states");
        }

        public static IEndpointRouteBuilder MapStateEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            IEndpointRouteBuilder statesGroup = endpoints.MapStateGroup();

            statesGroup.MapGet("", GetStates);
            statesGroup.MapPost("", SaveChanges);

            return endpoints;
        }

        private static Ok<IEnumerable<StateDto>> GetStates(StateService service)
        {
            IEnumerable<StateDto> list = service.GetStateList();
            return TypedResults.Ok(list);
        }

        

        private static IResult SaveChanges(StateService service, List<CreateStateRequest> request)
        {
            bool result = service.ManageStates(request);

            return TypedResults.Ok(result);
        }

    }
}
