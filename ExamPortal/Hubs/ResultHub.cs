using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ExamPortal.Hubs
{
    // Teachers and admins can connect; when a student finishes an exam the course teacher gets a live notification
    [Authorize(Roles = "Admin,Teacher")]
    public class ResultHub : Hub
    {
    }
}
