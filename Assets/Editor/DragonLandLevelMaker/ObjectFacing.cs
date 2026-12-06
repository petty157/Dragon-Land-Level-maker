using UnityEngine;

namespace DragonLand.LevelMaker
{
    internal static class ObjectFacing
    {
        internal static Transform Heading(GameObject root)
        {
            // Boss banks include inactive clones and stage helpers. Use the primary
            // actor selected by the native presentation rather than the first clone.
            foreach (BossPresentationDialogEffect effect in root.GetComponentsInChildren<BossPresentationDialogEffect>(true))
                if (effect.Boss != null && (effect.Boss.transform == root.transform || effect.Boss.transform.IsChildOf(root.transform)))
                    return effect.Boss.transform;
            IEnemy actor = root.GetComponent<IEnemy>();
            if(actor!=null)return actor.transform;
            // Editable library banks omit AI scripts. Keep their model heading
            // when placing them, rather than treating the empty wrapper as forward.
            if(root.GetComponent<DL_LevelMakerElement>()!=null)
            {
                Animator[] models=root.GetComponentsInChildren<Animator>(true);
                if(models.Length==1)return models[0].transform;
            }
            return root.transform;
        }

        internal static Quaternion Forward(GameObject root, Quaternion rotation)
        {
            return Align(root,rotation,Heading(root));
        }

        internal static Quaternion PreviewForward(GameObject root, Quaternion rotation)
        {
            // Library models have their gameplay scripts removed. Their one
            // Animator still records the native model-root heading.
            Transform heading=Heading(root);Animator[] models=heading.GetComponentsInChildren<Animator>(true);
            return Align(root,rotation,models.Length==1?models[0].transform:heading);
        }

        static Quaternion Align(GameObject root,Quaternion rotation,Transform heading)
        {
            Quaternion relative = Quaternion.Inverse(root.transform.rotation) * heading.rotation;
            Vector3 direction = rotation * relative * Vector3.forward;
            direction.y = 0;
            float yaw;
            if (direction.sqrMagnitude > .0001f)
                yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            else
            {
                // Flat native meshes can point their local Z vertically. Their
                // horizontal right axis still defines the heading without losing tilt.
                direction = rotation * relative * Vector3.right;
                direction.y = 0;
                if (direction.sqrMagnitude < .0001f) return rotation;
                yaw = Mathf.Atan2(-direction.z, direction.x) * Mathf.Rad2Deg;
            }
            return Quaternion.AngleAxis(-yaw, Vector3.up) * rotation;
        }
    }
}
