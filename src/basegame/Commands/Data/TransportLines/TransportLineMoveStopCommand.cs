using CSM.API.Commands;
using ProtoBuf;
using UnityEngine;

namespace CSM.BaseGame.Commands.Data.TransportLines
{
    /// <summary>
    ///     Called when a stop is moved.
    /// </summary>
    /// Sent by:
    /// - TransportHandler
    [ProtoContract]
    public class TransportLineMoveStopCommand : CommandBase
    {
        /// <summary>
        ///     The list of generated Array16 ids.
        /// </summary>
        [ProtoMember(1)]
        public ushort[] Array16Ids { get; set; }

        /// <summary>
        ///     If the ApplyChanges flag is set.
        /// </summary>
        [ProtoMember(2)]
        public bool ApplyChanges { get; set; }

        [ProtoMember(3)]
        public ushort Line { get; set; }

        [ProtoMember(4)]
        public ushort TempLine { get; set; }

        [ProtoMember(5)]
        public int LastMoveIndex { get; set; }

        [ProtoMember(6)]
        public int LastAddIndex { get; set; }

        [ProtoMember(7)]
        public Vector3 HitPosition { get; set; }

        [ProtoMember(8)]
        public bool FixedPlatform { get; set; }
    }
}
