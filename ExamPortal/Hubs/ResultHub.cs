using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ExamPortal.Hubs
{
    // Sadece yöneticiler bağlanabilir; öğrenci sınavı bitirince panele canlı bildirim gider
    [Authorize(Roles = "Admin")]
    public class ResultHub : Hub
    {
    }
}
