using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.Net;

namespace SermonNotesFunctionMinimal.Functions
{
    public class HelloHttpFunction
    {
        [Function("HelloHttp")]
        public HttpResponseData Run([HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.WriteString("Hello from minimal HTTP trigger!");
            return response;
        }
    }
}
