using System.Collections;
using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>
    /// Los cuerpos de los actores salen de los peatones del tráfico: se les quitan sus scripts y van donde va el actor.
    /// El 18-12 el adulto y el menor de P3 se quedaban en el origen del mundo (sobre la avenida del barrio) porque el
    /// Pedestrian del tráfico no se dejaba quitar mientras su PedestrianAnimatorBridge seguía puesto.
    /// </summary>
    public class Module02ActorBodyTests
    {
        private const string People = "Assets/_Project/Module02/Prefabs/Traffic/";

        [UnityTest]
        public IEnumerator An_adult_with_a_child_stays_with_the_actor_and_walks_with_it()
        {
#if UNITY_EDITOR
            GameObject adult = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(People + "PF_Person_Ch07.prefab");
            GameObject child = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(People + "PF_Person_Ch08.prefab");
            var actor = new GameObject("Actor").AddComponent<ScriptedActor>();
            try
            {
                actor.Configure(new[] { new Vector3(100f, 0f, 0f), new Vector3(110f, 0f, 0f) }, 1.4f, adult, child,
                    new Vector3(0.7f, 0f, -0.3f), 0.62f);
                yield return null;
                yield return null;

                Transform body = actor.transform.Find("Body");
                Assert.AreEqual(0, body.GetComponentsInChildren<MonoBehaviour>(true).Length, "los cuerpos quedan sin scripts del tráfico");
                Animator[] people = actor.GetComponentsInChildren<Animator>(true);
                Assert.AreEqual(2, people.Length, "adulto y menor");
                foreach (Animator person in people)
                    Assert.Less(Vector3.Distance(person.transform.position, actor.transform.position), 1.5f, person.name + " en el inicio del actor");

                actor.Go();
                yield return new WaitForSeconds(2f);
                Assert.Greater(actor.transform.position.x, 101f, "el actor camina");
                foreach (Animator person in people)
                    Assert.Less(Vector3.Distance(person.transform.position, actor.transform.position), 1.5f, person.name + " camina con el actor");
            }
            finally
            {
                Object.Destroy(actor.gameObject);
            }
#else
            yield break;
#endif
        }
    }
}
