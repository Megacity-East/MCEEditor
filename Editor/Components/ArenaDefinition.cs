using UnityEngine;

#if UNITY_EDITOR
using MCEEditor.Builder;
#endif

using MCELoader.Shared.ProxyTypes;
using MCEEditor.Components.MCEPrototypes;
using System.Linq;

#nullable enable
namespace MCEEditor.Components
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(BoxCollider))]
    public class ArenaDefinition : MCEComponentBase
    {
        public BoxCollider boxCollider => this.GetComponent<BoxCollider>();

        public ArenaType Type;
        public ArenaFlags Flags;
        public SpecialArenaBehaviorID SpecialArenaBehaviorID;

        [Range(0, 1)]
        public float QuickStopChance;

        public MCEPrototypeSet? StartLineGate;


        public void OnDrawGizmos()
        {
            Vector3 worldPos = this.transform.position;

            Gizmos.color = Color.yellow;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
        }

#if UNITY_EDITOR
        public override void ProcessBuildStage(ref BuildSession session)
        {
            Arena arena = new()
            {
                transform = this.transform,
                arenaType = this.Type,
                flags = this.Flags,
                specialArenaBehaviorID = this.SpecialArenaBehaviorID,

                boxExtents = Vector3.Scale(boxCollider.size, this.transform.lossyScale) / 2,

            };
            
            session.arenas.Add(arena);
            Debug.LogWarning("Arenas are only partially implemented");
        }
#endif
    }
}
