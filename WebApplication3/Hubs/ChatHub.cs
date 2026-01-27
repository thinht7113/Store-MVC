using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNet.SignalR;
using WebApplication3.Models;

namespace WebApplication3.Hubs
{
    public class ChatHub : Hub
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public async Task SendMessage(string name, string message)
        {
            var connectionId = Context.ConnectionId;
            
            // Save to DB
            var chatMsg = new ChatMessage
            {
                SenderId = connectionId,
                SenderName = name,
                ReceiverId = "Admin",
                Message = message,
                IsRead = false,
                Timestamp = DateTime.Now
            };
            db.ChatMessages.Add(chatMsg);
            await db.SaveChangesAsync();

            // Broadcast to Admins
            Clients.Group("Admins").receiveMessage(connectionId, name, message, chatMsg.Timestamp.ToString("HH:mm"));
            
            // AI Auto Reply (Simple Keyword Based)
            _ = Task.Run(async () => {
                await Task.Delay(1000); // Simulate typing
                string reply = GetAutoReply(message);
                if (!string.IsNullOrEmpty(reply))
                {
                    await Reply(connectionId, reply);
                }
            });
        }

        private string GetAutoReply(string msg)
        {
            msg = msg.ToLower();
            if (msg.Contains("chào") || msg.Contains("hello") || msg.Contains("hi"))
                return "Chào bạn! Tôi là trợ lý ảo AI. Tôi có thể giúp gì cho bạn về sản phẩm, giá cả hay bảo hành?";
            
            if (msg.Contains("giá") || msg.Contains("nhiêu tiền"))
                return "Giá sản phẩm bên em luôn tốt nhất thị trường ạ. Bạn đang quan tâm mẫu nào để em báo giá chi tiết?";

            if (msg.Contains("bảo hành"))
                return "Sản phẩm được bảo hành chính hãng 12 tháng tại các trung tâm ủy quyền toàn quốc bạn nhé.";

            if (msg.Contains("địa chỉ") || msg.Contains("ở đâu"))
                return "Shop em ở Hà Nội nhưng có ship COD toàn quốc. Anh/chị nhận hàng kiểm tra rồi mới thanh toán ạ.";

            if (msg.Contains("ship") || msg.Contains("vận chuyển"))
                return "Bên em miễn phí vận chuyển cho đơn hàng từ 1 triệu đồng. Giao hàng siêu tốc 2-4 ngày.";

            return ""; // No auto reply for complex queries, wait for human
        }

        public async Task Reply(string connectionId, string message)
        {
            // Save to DB
            var chatMsg = new ChatMessage
            {
                SenderId = "Admin",
                SenderName = "Support",
                ReceiverId = connectionId,
                Message = message,
                IsRead = true,
                Timestamp = DateTime.Now
            };
            db.ChatMessages.Add(chatMsg);
            await db.SaveChangesAsync();

            // Send to specific User
            Clients.Client(connectionId).receiveReply(message, chatMsg.Timestamp.ToString("HH:mm"));

            // Also Notify Admins (so they see the reply in their chat window)
            Clients.Group("Admins").receiveMessage("Admin", "Support", message, chatMsg.Timestamp.ToString("HH:mm"));
        }

        public void IdentifyAdmin()
        {
            Groups.Add(Context.ConnectionId, "Admins");
        }

        public override Task OnConnected()
        {
            return base.OnConnected();
        }

        public override Task OnDisconnected(bool stopCalled)
        {
            return base.OnDisconnected(stopCalled);
        }
    }
}
