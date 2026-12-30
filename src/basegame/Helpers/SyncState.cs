using CSM.API;
using CSM.API.Helpers;
using CSM.BaseGame.Injections;

namespace CSM.BaseGame.Helpers
{
    public static class SyncState
    {
        public static void ResetAfterFailure()
        {
            ArrayHandler.AbortApplying();
            TransportHandler.IsReplaying = false;

            FetchResource.DontFetchResource = false;
            FetchResource.DontRunPatch = false;
            FetchResource.ReturnFetchedAmount = -1;
            AddResource.DontAddResource = false;
            AddResource.DontRunPatch = false;
            AddPrivateIncome.DontRunPatch = false;

            if (IgnoreHelper.Instance.IsIgnored())
            {
                IgnoreHelper.Instance.ResetIgnore();
            }

            Chat.Instance?.PrintGameMessage(Chat.MessageType.Warning, "Warning: Synchronization problem detected. If you encounter problems, restart the multiplayer session!");
        }
    }
}
