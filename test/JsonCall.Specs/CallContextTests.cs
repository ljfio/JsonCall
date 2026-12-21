using JsonCall.Core.Model;
using JsonCall.Core.Protocol;

namespace JsonCall.Specs;

public sealed class CallContextTests
{
    private static JsonRpcCallContext NewContext() =>
        new(new JsonRpcRequest("m", null, JsonRpcId.FromNumber(1)));

    [Fact]
    public async Task CancelAfterCompleteDoesNotThrow()
    {
        var context = NewContext();

        await context.CompleteAsync();

        var exception = Record.Exception(context.Cancel);

        Assert.Null(exception);
    }

    [Fact]
    public async Task DisposeAfterCompleteDoesNotThrow()
    {
        var context = NewContext();

        await context.CompleteAsync();

        var exception = Record.Exception(context.Dispose);

        Assert.Null(exception);
    }

    [Fact]
    public void CancelBeforeCompleteStillSignalsTheToken()
    {
        var context = NewContext();

        context.Cancel();

        Assert.True(context.CancellationToken.IsCancellationRequested);
        context.Dispose();
    }

    [Fact]
    public async Task RepeatedCompleteIsSafe()
    {
        var context = NewContext();

        await context.CompleteAsync();
        await context.CompleteAsync();

        context.Cancel();
    }
}
