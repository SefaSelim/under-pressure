using UnityEngine;

namespace UnderPressure.Interaction
{
    /// <summary>Finds the parts a mechanic moves by their names in the model (the names are the contract with the 3D side).</summary>
    public static class ModelPart
    {
        /// <summary>The first active child called <paramref name="name"/>, or null. Rooms keep switched-off copies of old parts.</summary>
        public static Transform Find(Transform root, string name)
        {
            if (root == null || string.IsNullOrEmpty(name))
                return null;
            foreach (Transform t in root.GetComponentsInChildren<Transform>())
                if (t.name == name)
                    return t;
            return null;
        }

        public static T Find<T>(Transform root, string name) where T : Component
        {
            Transform t = Find(root, name);
            return t != null ? t.GetComponent<T>() : null;
        }
    }
}
