// Keeps this object on the submarine's pose without being part of the submarine prefab, so exterior
// effects (searchlights, hull bubbles) can be added without editing that prefab. Finds the submarine by
// name (scene root first) when no target is assigned.
using UnityEngine;

namespace UnderPressure.Sea
{
    [ExecuteAlways]
    [DefaultExecutionOrder(1000)] // after whatever moves the submarine
    public class FollowTarget : MonoBehaviour
    {
        public Transform target;
        public string targetName = "UnderPressure_Submarine";

        double _nextSearch;

        void LateUpdate()
        {
            if (target == null && !string.IsNullOrEmpty(targetName) && Time.realtimeSinceStartupAsDouble >= _nextSearch)
            {
                target = SeaLifeUtil.FindRoot(targetName);
                if (target == null) _nextSearch = Time.realtimeSinceStartupAsDouble + 1.0;   // missing target: retry once a second, not every frame
            }
            if (target == null) return;
            // Only write when it actually differs, so edit mode does not keep dirtying the scene.
            if ((transform.position - target.position).sqrMagnitude > 1e-8f || Quaternion.Angle(transform.rotation, target.rotation) > 0.01f)
                transform.SetPositionAndRotation(target.position, target.rotation);
        }
    }
}
