using Grpc.Core;
using System.Numerics;

namespace DotnetGrpcTest.Services;

public class AdditionService : Addition.AdditionBase
{
    public override Task<AdditionResponse> AddNumbers(AdditionRequest request, ServerCallContext context)
    {
        return Task.FromResult(new AdditionResponse
        {
            Sum = request.Value1 + request.Value2,
        });
    }
}
