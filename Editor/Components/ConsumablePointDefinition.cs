
using MCELoader.Shared.ProxyTypes;
using MCEEditor.Attributes;
using UnityEngine;

#if UNITY_EDITOR
using MCEEditor.Builder;
#endif


#nullable enable
namespace MCEEditor.Components
{
    [ExecuteInEditMode]
    public class ConsumablePoint : MCEComponentBase
    {
        [ReadOnly]
        public int ConsumableIndex;

        public PickupType Type;


        public void OnDrawGizmos()
        {
            Vector3 worldPos = this.transform.position;
            Gizmos.DrawIcon(worldPos, "Packages/com.unity.textmeshpro/Editor Resources/Gizmos/TMP - Font Asset Icon.psd", allowScaling: true);
            Gizmos.DrawWireSphere(worldPos, 0.1f);
        }

#if UNITY_EDITOR
        public override void ProcessBuildStage(ref BuildSession session)
        {
                   ConsumableIndex = session.consumablePoints.Count;
                   MCELoader.Shared.ProxyTypes.ConsumablePoint consumablePoint = new()
                   {
                       position = this.transform.position,
                       consumableType = this.Type,
                   };
                   session.consumablePoints.Add(consumablePoint);
        }
#endif
    }
}
