using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using MCEEditor.Builder;
using MCELoader.Shared;
#endif

namespace MCEEditor.Components
{

    public class SpawnPointWithOrientation : MCEComponentBase
    {
        public void OnDrawGizmosSelected()
        {
            Vector3 transformRotation = this.transform.rotation.eulerAngles;
            Vector3 rayDirection = new(0f,transformRotation.y,0f);
            Vector3 worldPos = this.transform.position;


            Gizmos.color = Color.magenta;
            Gizmos.matrix = Matrix4x4.TRS(worldPos,Quaternion.Euler(rayDirection),Vector3.one);
            Gizmos.DrawWireSphere(Vector3.zero,0.25f);
            Gizmos.DrawRay(Vector3.zero,Vector3.forward);
        }

        public void OnDrawGizmos()
        {
            
            Vector3 worldPos = this.transform.position;
            Gizmos.color = Color.magenta;
            Gizmos.matrix = Matrix4x4.TRS(worldPos,Quaternion.identity,Vector3.one);
            Gizmos.DrawSphere(Vector3.zero,0.1f);
        }

#if UNITY_EDITOR
        public override void ProcessBuildStage(ref BuildSession session)
        {
            MCELoader.Shared.ProxyTypes.SpawnPointWithOrientation point = new()
            {
                position = this.transform.position,
                degreesOnY = this.transform.rotation.eulerAngles.y % 360f, // make it wrap around if above 360!
            };

            session.spawnPoints.Add(point);
        }
#endif
    }
}
