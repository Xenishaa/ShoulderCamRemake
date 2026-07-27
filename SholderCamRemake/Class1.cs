using System.Collections;
using System.Reflection;
using BepInEx;
using Unity.Cinemachine;
using UnityEngine;


namespace yourname
{
    [BepInPlugin("com.xeno.gorillatag", "Ihatemyself", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Start()
        {
            StartCoroutine(RunTime());
        }

        private IEnumerator RunTime()
        {
            FieldInfo fi = typeof(GorillaCameraFollow).GetField("cinemachineFollow",
                BindingFlags.Instance | BindingFlags.NonPublic);

            while (fi != null)
            {
                foreach (GorillaCameraFollow gcf in Resources.FindObjectsOfTypeAll<GorillaCameraFollow>())
                {
                    Cinemachine3rdPersonFollow follow = fi.GetValue(gcf) as Cinemachine3rdPersonFollow;
                    if (follow != null)
                    {
                        follow.CameraCollisionFilter = 0;
                        follow.IgnoreTag = "Untagged";
                    }
                }
                yield return new WaitForSeconds(1f);
            }
        }
    }
}
