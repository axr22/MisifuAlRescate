using UnityEngine;

namespace MisifuAlRescate.Core
{
    /// <summary>
    /// Utilidades de compatibilidad entre Unity 2022.3 LTS y Unity 6
    /// (Rigidbody2D.velocity → linearVelocity) y búsqueda profunda de hijos.
    /// </summary>
    public static class UnityCompat
    {
        public static Vector2 GetVelocity(this Rigidbody2D rb)
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        public static void SetVelocity(this Rigidbody2D rb, Vector2 value)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = value;
#else
            rb.velocity = value;
#endif
        }

        /// <summary>Busca recursivamente un hijo por nombre exacto.</summary>
        public static Transform FindDeep(this Transform root, string childName)
        {
            if (root == null) return null;
            if (root.name == childName) return root;
            foreach (Transform child in root)
            {
                Transform found = child.FindDeep(childName);
                if (found != null) return found;
            }
            return null;
        }
    }
}
