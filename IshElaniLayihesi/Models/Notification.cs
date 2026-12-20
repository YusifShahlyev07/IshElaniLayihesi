using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Notification : IEntity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public Guid RecipientID { get; set; }
        public string? Message { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }


        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}
