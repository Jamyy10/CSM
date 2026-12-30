using System.Collections;
using CSM.API.Commands;
using CSM.API.Helpers;
using CSM.BaseGame.Commands.Data.TransportLines;
using CSM.BaseGame.Helpers;
using CSM.BaseGame.Injections;
using ColossalFramework;

namespace CSM.BaseGame.Commands.Handler.TransportLines
{
    public class TransportLineAddStopHandler : CommandHandler<TransportLineAddStopCommand>
    {
        protected override void Handle(TransportLineAddStopCommand command)
        {
            TransportTool tool = Singleton<ToolSimulator>.instance.GetTool<TransportTool>(command.SenderId);

            ArrayHandler.StartApplying(command.Array16Ids, null);

            IgnoreHelper.Instance.StartIgnore();

            int mode = ReflectionHelper.GetEnumValue(typeof(TransportTool).GetNestedType("Mode", ReflectionHelper.AllAccessFlags), "AddStops");
            ReflectionHelper.SetAttr(tool, "m_mode", mode);
            ReflectionHelper.SetAttr(tool, "m_errors", ToolBase.ToolErrors.None);
            ReflectionHelper.SetAttr(tool, "m_line", command.Line);
            ReflectionHelper.SetAttr(tool, "m_tempLine", command.TempLine);
            ReflectionHelper.SetAttr(tool, "m_lastAddIndex", command.LastAddIndex);
            ReflectionHelper.SetAttr(tool, "m_hitPosition", command.HitPosition);
            ReflectionHelper.SetAttr(tool, "m_fixedPlatform", command.FixedPlatform);

            IEnumerator addStop = (IEnumerator)ReflectionHelper.Call(tool, "AddStop");
            TransportHandler.IsReplaying = true;
            addStop.MoveNext();
            TransportHandler.IsReplaying = false;

            IgnoreHelper.Instance.EndIgnore();

            ArrayHandler.StopApplying();
        }
    }
}
