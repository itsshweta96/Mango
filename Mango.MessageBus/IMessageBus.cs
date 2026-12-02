using System;
using System.Collections.Generic;
using System.Text;

namespace Mango.MessageBus
{
    public interface IMessageBus
    {
        Task PublishMessage(string queue_topic_Name, object message); // need queue name, where we have to publish the message
    }
}
