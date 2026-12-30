using CSM.API.Commands;
using ProtoBuf;
using UnityEngine;

namespace CSM.BaseGame.Commands.Data.TransportLines
{
    /// <summary>
    ///     Called when a stop is added to the transport line.
    /// </summary>
    /// Sent by:
    /// - TransportHandler
    [ProtoContract]
    public class TransportLineAddStopCommand : CommandBase
    {
        /// <summary>
        ///     The list of generated Array16 ids.
        /// </summary>
        [ProtoMember(1)]
        public ushort[] Array16Ids { get; set; }

        [ProtoMember(2)]
        public ushort Line { get; set; }

        [ProtoMember(3)]
        public ushort TempLine { get; set; }

        [ProtoMember(4)]
        public int LastAddIndex { get; set; }

        [ProtoMember(5)]
        public Vector3 HitPosition { get; set; }

        [ProtoMember(6)]
        public bool FixedPlatform { get; set; }
    }
}
