using Microsoft.JSInterop;

namespace ZCodBlazorCourse
{
    public class JSObject
    {
        private readonly Lazy<Task<IJSObjectReference>> module;
        public JSObject(IJSRuntime js)
        {
            module = new(() => js.InvokeAsync<IJSObjectReference>("import" , "/js/main2.js").AsTask());
        }

        public async ValueTask<string> GetMyName(string name)
        {
            var myModule = await module.Value;
            return await myModule.InvokeAsync<string>(nameof(GetMyName), name);
        }
    }
}
