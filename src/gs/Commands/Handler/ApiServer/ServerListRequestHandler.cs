using System;
using CSM.GS.Commands.Data.ApiServer;
using CSM.GS.Helpers;

namespace CSM.GS.Commands.Handler.ApiServer
{
    public class ServerListRequestHandler : ApiCommandHandler<ServerListRequestCommand>
    {
        protected override void Handle(ServerListRequestCommand command)
        {
            worker.SendToServer(sender, ServerListBuilder.Build(worker.PublicServers, DateTime.UtcNow));
        }
    }
}
