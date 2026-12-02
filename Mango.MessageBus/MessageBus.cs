using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;


namespace Mango.MessageBus
{
    public class MessageBus : IMessageBus
    {
        private string connectionString = "Endpoint=sb://mangowebsp.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=RPslwt6GgYuP2QxNbnzXlo9g3lUYvR+qS+ASbOUalL0=";

        public async Task PublishMessage(string queue_topic_Name, object message)
        {
            await using var client = new ServiceBusClient(connectionString); 

            ServiceBusSender sender = client.CreateSender(queue_topic_Name); //to send a message to the service bus.

            var jsonMessage = JsonConvert.SerializeObject(message); //serializing the message object to json format, because service bus only accepts the message in string format.

            ServiceBusMessage busMessage = new ServiceBusMessage(jsonMessage);

            await sender.SendMessageAsync(busMessage);
            //await client.DisposeAsync(); not needed because we are using await using, it will automatically dispose the client after the execution of the method.

        }
    }
}
