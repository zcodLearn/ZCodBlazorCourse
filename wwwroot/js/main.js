

function GetData() {
    // call c#
    DotNet.invokeMethodAsync("ZCodBlazorCourse", "GetDataFromJS" , "alireza");
}

function GetData2(dotNetRef) {
    // call c#
    dotNetRef.invokeMethodAsync("GetDataFromJS2" , "mohamad");
}